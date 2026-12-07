using libCompEmp;

namespace CEConsole;

internal sealed class Menu(IRepository repository)
{
    private const int BackOrExit = 5;

    public void Run()
    {
        try
        {
            RunMenu("Менеджмент компаний и сотрудников",
                ["Управление компаниями", "Управление сотрудниками", "Просмотр данных", "Очистка всех данных", "Выход"],
                ManageCompanies, ManageEmployees, ShowData, ClearData);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
        }

        ViewUtils.PrintMessage("Работа завершена.");
    }

    private static void RunMenu(string title, string[] options, params Action[] actions)
    {
        while (true)
        {
            ViewUtils.PrintHeader(title);
            for (var index = 0; index < options.Length; index++)
                Console.WriteLine($"{index + 1}. {options[index]}");

            var choice = ConsoleInput.ReadInt("Выберите пункт: ");
            if (choice == BackOrExit)
                return;

            if (choice < 1 || choice > actions.Length)
            {
                ViewUtils.PrintError("Выберите пункт меню от 1 до 5.");
                continue;
            }

            actions[choice - 1]();
        }
    }

    private void ManageCompanies() =>
        RunMenu("Управление компаниями",
            ["Добавить компанию", "Показать список компаний", "Обновить компанию", "Удалить компанию", "Назад"],
            AddCompany, ShowCompanies, UpdateCompany, RemoveCompany);

    private void ManageEmployees() =>
        RunMenu("Управление сотрудниками",
            ["Добавить сотрудника", "Показать сотрудников", "Обновить сотрудника", "Удалить сотрудника", "Назад"],
            AddEmployee, ShowEmployees, UpdateEmployee, RemoveEmployee);

    private void AddCompany()
    {
        var name = ReadName("Название компании: ");
        if (name is null)
            return;

        var company = repository.AddCompany(name);
        if (company is null)
        {
            ViewUtils.PrintError("Не удалось добавить компанию.");
            return;
        }

        ViewUtils.PrintMessage($"Компания добавлена. ID: {company.Id}.");
    }

    private void ShowCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = repository.GetCompanies().ToArray();
        ViewUtils.PrintMessage($"Всего компаний: {companies.Length}");
        foreach (var company in companies)
            ViewUtils.PrintCompanyInfo(company);
    }

    private void UpdateCompany()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        var name = ReadName("Новое название: ");
        if (name is null)
            return;

        repository.UpdateCompany(new Company(name, company.Id));
        ViewUtils.PrintMessage("Название компании обновлено.");
    }

    private void RemoveCompany()
    {
        var company = ReadCompany();
        if (company is null || !Confirm($"Удалить компанию «{company.Name}» и её сотрудников?"))
            return;

        repository.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания и её сотрудники удалены.");
    }

    private void AddEmployee()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        var name = ReadName("Имя сотрудника: ");
        if (name is null)
            return;

        var employee = repository.AddEmployee(name, company.Id);
        if (employee is null)
        {
            ViewUtils.PrintError("Не удалось добавить сотрудника.");
            return;
        }

        ViewUtils.PrintMessage($"Сотрудник добавлен. ID: {employee.Id}.");
    }

    private void ShowEmployees()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        ViewUtils.PrintHeader($"Сотрудники компании «{company.Name}»");
        PrintEmployees(company);
    }

    private void UpdateEmployee()
    {
        var employee = ReadEmployee();
        if (employee?.Company is not Company company)
            return;

        var name = ReadName("Новое имя: ");
        if (name is null)
            return;

        repository.UpdateEmployee(new Employee(name, employee.Id, company.Id), company);
        ViewUtils.PrintMessage("Имя сотрудника обновлено.");
    }

    private void RemoveEmployee()
    {
        var employee = ReadEmployee();
        if (employee?.Company is not Company company || !Confirm($"Удалить сотрудника «{employee.Name}»?"))
            return;

        repository.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage("Сотрудник удалён.");
    }

    private void ShowData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = repository.GetCompanies().ToArray();
        ViewUtils.PrintMessage($"Всего компаний: {companies.Length}");
        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            PrintEmployees(company);
        }
    }

    private void ClearData()
    {
        if (!Confirm("Очистить все данные?"))
            return;

        foreach (var company in repository.GetCompanies())
            repository.RemoveCompany(company);

        ViewUtils.PrintMessage("Все данные очищены.");
    }

    private void PrintEmployees(Company company)
    {
        var employees = repository.GetEmployees(company).ToArray();
        if (employees.Length == 0)
            ViewUtils.PrintMessage("  Сотрудников нет.");

        foreach (var employee in employees)
            ViewUtils.PrintEmployeeInfo(employee);
    }

    private Company? ReadCompany()
    {
        var id = ConsoleInput.ReadInt("ID компании: ");
        if (id <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть больше нуля.");
            return null;
        }

        var company = repository.GetCompany(id);
        if (company is null)
            ViewUtils.PrintError("Компания не найдена.");

        return company;
    }

    private Employee? ReadEmployee()
    {
        var company = ReadCompany();
        if (company is null)
            return null;

        var id = ConsoleInput.ReadInt("ID сотрудника: ");
        if (id <= 0)
        {
            ViewUtils.PrintError("ID сотрудника должен быть больше нуля.");
            return null;
        }

        var employee = repository.GetEmployee(id, company.Id);
        if (employee is null)
            ViewUtils.PrintError("Сотрудник не найден.");

        return employee;
    }

    private static string? ReadName(string prompt)
    {
        var name = ConsoleInput.ReadString(prompt)?.Trim();
        if (!string.IsNullOrEmpty(name))
            return name;

        ViewUtils.PrintError("Имя или название не может быть пустым.");
        return null;
    }

    private static bool Confirm(string prompt)
    {
        var confirmed = ConsoleInput.Confirm(prompt);
        if (!confirmed)
            ViewUtils.PrintMessage("Действие отменено.");

        return confirmed;
    }
}
