namespace CEConsole;

internal static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            var input = ReadString(prompt);
            if (input is null)
                throw new EndOfStreamException();

            if (int.TryParse(input, out var value))
                return value;

            ViewUtils.PrintError("Введите целое число.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите действие")
    {
        while (true)
        {
            var input = ReadString($"{prompt} [y/n]: ")?.Trim().ToLowerInvariant();
            switch (input)
            {
                case "y" or "yes" or "да" or "д":
                    return true;
                case null or "n" or "no" or "нет" or "н":
                    return false;
                default:
                    ViewUtils.PrintError("Введите «да» или «нет» (y/n).");
                    break;
            }
        }
    }
}
