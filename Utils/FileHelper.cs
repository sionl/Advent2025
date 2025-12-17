namespace Advent2025.Utils;

internal static class FileHelper
{
    private const string FilePath = "C:\\GIT\\sionl\\Advent2025\\";

    public static string[] ReadFile(string fileName)
    {
        var fullPath = Path.Combine(FilePath, fileName);
        return File.ReadAllText(fullPath).Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    }

    public static void SaveOutput(string data, string fileName)
    {
        Console.WriteLine("Result");
        Console.WriteLine(data);

        var fullPath = Path.Combine(FilePath, fileName);
        using StreamWriter writer = new StreamWriter(fullPath);
        writer.Write(data);
    }
}
