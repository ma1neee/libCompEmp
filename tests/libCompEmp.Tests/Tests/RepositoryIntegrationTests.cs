namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void RepositoryAndFactory_ShareContextWithEmployeesInDifferentCompanies()
    {
        using var scope = new RepositoryTestScope();
        var repository = scope.Repository;

        var first = repository.AddCompany("TechCorp")!;
        var second = repository.AddCompany("SoftStudio")!;
        var ivan = repository.AddEmployee("Иван", first)!;
        var maria = repository.AddEmployee("Мария", first.Id)!;
        var alex = repository.AddEmployee("Алекс", second)!;

        Assert.Equal(new[] { first, second }, scope.Context.Companies);
        Assert.Same(first, repository.GetCompany(first.Id));
        Assert.Same(second, repository.GetCompany(second.Id));
        Assert.Equal(ivan.Id, alex.Id);
        Assert.Same(ivan, repository.GetEmployee(ivan.Id, first.Id));
        Assert.Same(maria, repository.GetEmployee(maria.Id, first.Id));
        Assert.Same(alex, repository.GetEmployee(alex.Id, second.Id));
        Assert.Equal(new[] { ivan, maria }, repository.GetEmployees(first));
        Assert.Same(alex, Assert.Single(repository.GetEmployees(second)));
        Assert.Same(first, ivan.Company);
        Assert.Same(first, maria.Company);
        Assert.Same(second, alex.Company);
    }

    [Fact]
    public void RemoveCompany_CascadesOnlyToItsEmployees()
    {
        using var scope = new RepositoryTestScope();
        var repository = scope.Repository;
        var removed = repository.AddCompany("Каскад")!;
        var first = repository.AddEmployee("Первый", removed)!;
        var second = repository.AddEmployee("Второй", removed)!;
        var other = repository.AddCompany("Остаётся")!;
        var unaffected = repository.AddEmployee("Алекс", other)!;

        repository.RemoveCompany(removed);

        Assert.Same(other, Assert.Single(scope.Context.Companies));
        Assert.Null(repository.GetCompany(removed.Id));
        Assert.Null(repository.GetEmployee(first.Id, removed.Id));
        Assert.Null(repository.GetEmployee(second.Id, removed.Id));
        Assert.Empty(removed.Employees);
        Assert.Null(first.Company);
        Assert.Null(second.Company);
        Assert.Same(unaffected, repository.GetEmployee(unaffected.Id, other.Id));
        Assert.Same(other, unaffected.Company);
    }

    [Fact]
    public void Factory_UsesCurrentMaximumAndRestartsWhenCollectionIsEmpty()
    {
        using var scope = new RepositoryTestScope();
        var repository = scope.Repository;
        var imported = new Company("Импорт", 40);
        repository.AddCompanies([imported]);
        repository.AddEmployees([new Employee("Сотрудник из списка", 6, imported.Id)], imported);

        var company = scope.Factory.CreateCompany("Новая");
        var employee = scope.Factory.CreateEmployee("Иван", imported.Id);
        repository.RemoveCompany(company);
        var companyAfterRemoval = repository.AddCompany("Следующая")!;
        repository.AddCompanies([]);
        var companyAfterClear = repository.AddCompany("С начала")!;

        Assert.Equal(41, company.Id);
        Assert.NotNull(employee);
        Assert.Equal(7, employee.Id);
        Assert.Same(imported, employee.Company);
        Assert.Equal(41, companyAfterRemoval.Id);
        Assert.Equal(1, companyAfterClear.Id);
    }

    [Fact]
    public void Factory_Disposed_RejectsCreation()
    {
        using var scope = new RepositoryTestScope();
        var company = scope.Repository.AddCompany("Тест")!;

        scope.Factory.Dispose();
        scope.Factory.Dispose();

        Assert.Throws<ObjectDisposedException>(() => scope.Factory.CreateCompany("Новая"));
        Assert.Throws<ObjectDisposedException>(() => scope.Factory.CreateEmployee("Иван", company));
        Assert.Throws<ObjectDisposedException>(() => scope.Factory.CreateEmployee("Мария", company.Id));
        Assert.Same(company, Assert.Single(scope.Context.Companies));
        Assert.Empty(company.Employees);
    }
}
