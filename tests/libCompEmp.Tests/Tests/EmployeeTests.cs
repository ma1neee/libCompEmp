namespace libCompEmp.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        using var scope = new RepositoryTestScope(registerFactory: false);
        var company = new Company("Тест", 1);
        scope.Repository.AddCompanies([company]);

        var byCompany = scope.Repository.AddEmployee("Иван", company);
        var byId = scope.Repository.AddEmployee("Иван", company.Id);

        Assert.Null(byCompany);
        Assert.Null(byId);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompany_AddsLinkedEmployee()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;

        var employee = scope.Repository.AddEmployee("Иван", company);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployee_ByCompanyId_AddsLinkedEmployee()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;

        var employee = scope.Repository.AddEmployee("Петров", company.Id);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployee_Twice_AssignsSequentialIds()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;

        var first = scope.Repository.AddEmployee("Иван", company)!;
        var second = scope.Repository.AddEmployee("Мария", company)!;

        Assert.Equal(new[] { 1, 2 }, new[] { first.Id, second.Id });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Employee_InvalidName_ThrowsArgumentException(string? name)
    {
        var company = new Company("Тест", 3);
        var employee = new Employee("Иван", 1, company.Id);

        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, company.Id));
        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, company));
        Assert.Throws<ArgumentException>(() => { employee.Name = name!; });
        Assert.Equal("Иван", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Null(employee.Company);
    }

    [Fact]
    public void Employee_NullCompanyObject_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Employee("Иван", 1, null!));
    }

    [Fact]
    public void AddEmployee_MissingCompanyOrBlankName_ReturnsNull()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var missing = new Company("Не сохранена", 99);

        var byObject = scope.Repository.AddEmployee("Иван", missing);
        var byId = scope.Repository.AddEmployee("Иван", missing.Id);
        var blank = scope.Repository.AddEmployee(" ", company);
        var nullCompany = scope.Repository.AddEmployee("Иван", (Company?)null);

        Assert.Null(byObject);
        Assert.Null(byId);
        Assert.Null(blank);
        Assert.Null(nullCompany);
        Assert.Empty(company.Employees);
        Assert.Empty(missing.Employees);
    }

    [Fact]
    public void GetEmployees_ReturnsOnlyEmployeesFromRequestedCompany()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Первая")!;
        var first = scope.Repository.AddEmployee("Иван", company)!;
        var second = scope.Repository.AddEmployee("Мария", company)!;
        var otherCompany = scope.Repository.AddCompany("Вторая")!;
        scope.Repository.AddEmployee("Алекс", otherCompany);

        var employees = scope.Repository.GetEmployees(company);

        Assert.Equal(new[] { first, second }, employees);
    }

    [Fact]
    public void GetEmployees_NullOrUnknownCompany_ReturnsEmptyCollection()
    {
        using var scope = new RepositoryTestScope();
        var missing = new Company("Не сохранена", 99);

        var fromNull = scope.Repository.GetEmployees(null);
        var fromMissing = scope.Repository.GetEmployees(missing);

        Assert.Empty(fromNull);
        Assert.Empty(fromMissing);
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsStoredInstance()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var employee = scope.Repository.AddEmployee("Иван", company)!;

        var result = scope.Repository.GetEmployee(employee.Id, company.Id);

        Assert.Same(employee, result);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    [InlineData(99, 1)]
    [InlineData(1, 99)]
    public void GetEmployee_InvalidOrUnknownIds_ReturnsNull(int employeeId, int companyId)
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        scope.Repository.AddEmployee("Иван", company);

        var result = scope.Repository.GetEmployee(employeeId, companyId);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_ExistingId_RenamesStoredEmployeeAndPreservesLink()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var employee = scope.Repository.AddEmployee("Иван", company)!;
        var updated = new Employee("Иван Петров", employee.Id, company.Id);

        var result = scope.Repository.UpdateEmployee(updated, company);

        Assert.NotNull(result);
        Assert.Same(employee, result);
        Assert.Equal("Иван Петров", result.Name);
        Assert.Equal(1, result.Id);
        Assert.Same(company, result.Company);
        Assert.Equal(company.Id, result.CompanyId);
    }

    [Fact]
    public void UpdateEmployee_UnknownId_ReturnsNull()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var employee = new Employee("Иван", 99, company.Id);

        var result = scope.Repository.UpdateEmployee(employee, company);

        Assert.Null(result);
    }

    [Fact]
    public void RemoveEmployee_DetachesEmployeeAndToleratesRepeatedRemoval()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var employee = scope.Repository.AddEmployee("Иван", company)!;
        var key = new Employee(employee.Name, employee.Id, company.Id);

        scope.Repository.RemoveEmployee(key, company);
        scope.Repository.RemoveEmployee(key, company);

        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(scope.Repository.GetEmployee(employee.Id, company.Id));
    }

    [Fact]
    public void AddEmployees_ReplacesListAndReassignsLinks()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var replaced = scope.Repository.AddEmployee("Иван", company)!;
        var incoming = new Employee("Мария", 8, 99);

        var count = scope.Repository.AddEmployees([incoming], company);

        Assert.Equal(1, count);
        Assert.Same(incoming, Assert.Single(company.Employees));
        Assert.Null(replaced.Company);
        Assert.Same(company, incoming.Company);
        Assert.Equal(company.Id, incoming.CompanyId);
    }

    [Fact]
    public void AddEmployees_AcceptsSameListAndCanClearIt()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var employee = scope.Repository.AddEmployee("Иван", company)!;

        var count = scope.Repository.AddEmployees(company.Employees, company);
        var afterReplace = scope.Repository.GetEmployees(company);
        var afterClear = scope.Repository.AddEmployees([], company);

        Assert.Equal(1, count);
        Assert.Same(employee, Assert.Single(afterReplace));
        Assert.Equal(0, afterClear);
        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
    }

    [Fact]
    public void EmployeeOperations_RejectNullArgumentsWhereRequired()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var employee = new Employee("Иван", 1, company.Id);

        Assert.Throws<ArgumentNullException>(() => scope.Repository.AddEmployees(null!, company));
        Assert.Throws<ArgumentNullException>(() => scope.Repository.AddEmployees([], null!));
        Assert.Throws<ArgumentNullException>(() => scope.Repository.UpdateEmployee(null!, company));
        Assert.Throws<ArgumentNullException>(() => scope.Repository.UpdateEmployee(employee, null!));
    }
}
