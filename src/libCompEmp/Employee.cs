namespace libCompEmp;

public class Employee
{
    private string _name = string.Empty;

    public Employee(string name, int id, int companyId)
    {
        Name = name;
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
        : this(name, id, (company ?? throw new ArgumentNullException(nameof(company))).Id)
    {
        Company = company;
    }

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Укажите имя сотрудника.", nameof(Name));

            _name = value;
        }
    }

    public int CompanyId { get; set; }
    public Company? Company { get; set; }
}
