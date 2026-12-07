namespace libCompEmp;

public class Company
{
    private string _name = string.Empty;

    public Company(string name, int id)
    {
        Name = name;
        Id = id;
        Employees = new List<Employee>();
    }

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Укажите название компании.", nameof(Name));

            _name = value;
        }
    }

    public List<Employee> Employees { get; set; }
}
