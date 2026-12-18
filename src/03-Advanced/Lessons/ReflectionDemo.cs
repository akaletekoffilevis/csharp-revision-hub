namespace Advanced.Lessons;

public class Sample { public int Id { get; set; } public string Name { get; set; } = ""; }

public static class ReflectionDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Reflection ---");
        var type = typeof(Sample);
        Console.WriteLine($"Type: {type.FullName}");
        foreach (var prop in type.GetProperties())
            Console.WriteLine($"  Property: {prop.Name} ({prop.PropertyType.Name})");

        // instantiate + set via reflection
        var obj = Activator.CreateInstance(type)!;
        type.GetProperty("Id")!.SetValue(obj, 42);
        type.GetProperty("Name")!.SetValue(obj, "via reflection");
        Console.WriteLine($"  Instance: {obj}");
    }
}