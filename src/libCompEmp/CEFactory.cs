namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var companies = _repo.Context.Companies;
        var id = companies.Count == 0 ? 1 : checked(companies.Max(company => company.Id) + 1);
        var company = new Company(companyName, id);
        companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var company = _repo.GetCompany(companyId);
        if (company is null || string.IsNullOrWhiteSpace(employeeName))
            return null;

        var employees = company.Employees;
        var id = employees.Count == 0 ? 1 : checked(employees.Max(employee => employee.Id) + 1);
        var employee = new Employee(employeeName, id, company);
        employees.Add(employee);
        return employee;
    }

    public Employee? CreateEmployee(string employeeName, Company? company)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return company is null ? null : CreateEmployee(employeeName, company.Id);
    }

    public void Dispose()
    {
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
