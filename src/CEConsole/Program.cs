using System.Text;

namespace CEConsole;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        using var dependencies = new AppContextInitializer();
        var app = new Menu(dependencies.Repository);
        app.Run();
    }
}
