namespace libCompEmp.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        using var scope = new RepositoryTestScope(registerFactory: false);

        var result = scope.Repository.AddCompany("Тест");

        Assert.Null(result);
        Assert.Empty(scope.Context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory_AddsToContext()
    {
        using var scope = new RepositoryTestScope();

        var company = scope.Repository.AddCompany("Тест");

        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Equal("Тест", company.Name);
        Assert.Same(company, Assert.Single(scope.Context.Companies));
    }

    [Fact]
    public void AddCompany_ThreeTimes_AssignsSequentialIds()
    {
        using var scope = new RepositoryTestScope();

        var first = scope.Repository.AddCompany("Первая")!;
        var second = scope.Repository.AddCompany("Вторая")!;
        var third = scope.Repository.AddCompany("Третья")!;

        Assert.Equal(new[] { 1, 2, 3 }, new[] { first.Id, second.Id, third.Id });
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Company_InvalidName_ThrowsArgumentException(string? name)
    {
        var company = new Company("Тест", 1);

        Assert.Throws<ArgumentException>(() => new Company(name!, 1));
        Assert.Throws<ArgumentException>(() => { company.Name = name!; });
        Assert.Equal("Тест", company.Name);
    }

    [Fact]
    public void AddCompany_InvalidName_DoesNotChangeContext()
    {
        using var scope = new RepositoryTestScope();

        Assert.Throws<ArgumentException>(() => scope.Repository.AddCompany(" "));
        Assert.Empty(scope.Context.Companies);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        using var scope = new RepositoryTestScope();
        var first = scope.Repository.AddCompany("Первая")!;
        var second = scope.Repository.AddCompany("Вторая")!;

        var companies = scope.Repository.GetCompanies();

        Assert.Equal(new[] { first, second }, companies);
    }

    [Fact]
    public void GetCompany_ExistingId_ReturnsStoredInstance()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;

        var result = scope.Repository.GetCompany(company.Id);

        Assert.Same(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(99)]
    public void GetCompany_InvalidOrUnknownId_ReturnsNull(int id)
    {
        using var scope = new RepositoryTestScope();
        scope.Repository.AddCompany("Тест");

        var result = scope.Repository.GetCompany(id);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ExistingId_RenamesStoredCompanyAndPreservesEmployees()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Старое название")!;
        var employee = scope.Repository.AddEmployee("Иван", company);
        var updated = new Company("Новое название", company.Id);

        var result = scope.Repository.UpdateCompany(updated);

        Assert.NotNull(result);
        Assert.Same(company, result);
        Assert.Equal("Новое название", result.Name);
        Assert.Equal(1, result.Id);
        Assert.Same(employee, Assert.Single(result.Employees));
    }

    [Fact]
    public void UpdateCompany_UnknownId_ReturnsNull()
    {
        using var scope = new RepositoryTestScope();
        var company = new Company("Тест", 99);

        var result = scope.Repository.UpdateCompany(company);

        Assert.Null(result);
    }

    [Fact]
    public void RemoveCompany_RemovesCompanyAndDetachesEmployees()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;
        var employee = scope.Repository.AddEmployee("Иван", company)!;
        var key = new Company(company.Name, company.Id);

        scope.Repository.RemoveCompany(key);

        Assert.Empty(scope.Context.Companies);
        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(scope.Repository.GetCompany(company.Id));
    }

    [Fact]
    public void AddCompanies_ReplacesContentsAndEmptyListClearsContext()
    {
        using var scope = new RepositoryTestScope();
        var repository = scope.Repository;
        repository.AddCompany("Исходная");
        var replacement = new Company("Новая", 8);

        var added = repository.AddCompanies([replacement]);
        var afterReplace = repository.GetCompanies();
        var remaining = repository.AddCompanies([]);

        Assert.Equal(1, added);
        Assert.Same(replacement, Assert.Single(afterReplace));
        Assert.Equal(0, remaining);
        Assert.Empty(scope.Context.Companies);
    }

    [Fact]
    public void CompanyOperations_RejectNullArgumentsWhereRequired()
    {
        using var scope = new RepositoryTestScope();

        Assert.Throws<ArgumentNullException>(() => scope.Repository.AddCompanies(null!));
        Assert.Throws<ArgumentNullException>(() => scope.Repository.UpdateCompany(null!));
    }
}
