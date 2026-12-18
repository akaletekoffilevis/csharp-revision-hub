using System.Text.Json;

namespace Intermediate.Lessons;

public record PersonDto(string Name, int Age);

public static class FileJson
{
    public static void Run()
    {
        Console.WriteLine("\n--- File I/O & JSON ---");
        var p = new PersonDto("Alice", 30);
        string json = JsonSerializer.Serialize(p, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);
        var back = JsonSerializer.Deserialize<PersonDto>(json);
        Console.WriteLine($"deserialized: {back}");

        // file write/read (temp)
        string path = Path.Combine(Path.GetTempPath(), "demo.txt");
        File.WriteAllText(path, "hello file");
        Console.WriteLine($"read: {File.ReadAllText(path)}");
        File.Delete(path);
    }
}