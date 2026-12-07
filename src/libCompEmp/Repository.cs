namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public ApplicationContext Context { get; }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public Company? AddCompany(string companyName) => _factory?.CreateCompany(companyName);

    public int AddCompanies(List<Company> companieslist)
    {
        ArgumentNullException.ThrowIfNull(companieslist);
        Context.Companies.Clear();
        foreach (var company in companieslist)
            Context.Companies.Add(company);

        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);
        var storedCompany = GetCompany(company.Id);
        if (storedCompany is not null)
            storedCompany.Name = company.Name;

        return storedCompany;
    }

    public void RemoveCompany(Company? company)
    {
        var storedCompany = company is null ? null : GetCompany(company.Id);
        if (storedCompany is null)
            return;

        foreach (var employee in storedCompany.Employees)
            employee.Company = null;

        storedCompany.Employees.Clear();
        Context.Companies.Remove(storedCompany);
    }

    public IEnumerable<Company> GetCompanies() => Context.Companies.ToArray();

    public Company? GetCompany(int id) =>
        id <= 0 ? null : Context.Companies.FirstOrDefault(company => company.Id == id);

    public Employee? AddEmployee(string employeeName, Company? company) =>
        _factory?.CreateEmployee(employeeName, company);

    public Employee? AddEmployee(string employeeName, int companyId) =>
        _factory?.CreateEmployee(employeeName, companyId);

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ArgumentNullException.ThrowIfNull(emplist);
        ArgumentNullException.ThrowIfNull(company);
        var storedCompany = GetCompany(company.Id);
        if (storedCompany is null)
            return 0;

        // Копия нужна, если передан список Employees самой компании.
        var employees = emplist.ToArray();
        foreach (var employee in storedCompany.Employees)
            employee.Company = null;

        storedCompany.Employees.Clear();
        foreach (var employee in employees)
        {
            employee.CompanyId = storedCompany.Id;
            employee.Company = storedCompany;
            storedCompany.Employees.Add(employee);
        }

        return employees.Length;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);
        var storedEmployee = GetEmployee(employee.Id, company.Id);
        if (storedEmployee is not null)
            storedEmployee.Name = employee.Name;

        return storedEmployee;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);
        var storedCompany = GetCompany(company.Id);
        if (storedCompany is null)
            return;

        var storedEmployee = FindEmployee(employee.Id, storedCompany);
        if (storedEmployee is null)
            return;

        storedCompany.Employees.Remove(storedEmployee);
        storedEmployee.Company = null;
    }

    public IEnumerable<Employee> GetEmployees(Company? company) =>
        company is null ? [] : GetCompany(company.Id)?.Employees.ToArray() ?? [];

    public Employee? GetEmployee(int employeeId, int companyId) =>
        FindEmployee(employeeId, GetCompany(companyId));

    private static Employee? FindEmployee(int id, Company? company) =>
        id <= 0 ? null : company?.Employees.FirstOrDefault(employee => employee.Id == id);
}
