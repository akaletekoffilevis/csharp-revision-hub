using Microsoft.Extensions.DependencyInjection;

namespace Advanced.Lessons;

public interface IGreeter { string Greet(string name); }
public class Greeter : IGreeter { public string Greet(string name) => $"Hello, {name}!"; }

public static class DependencyInjection
{
    public static void Run()
    {
        Console.WriteLine("\n--- Dependency Injection (MS.DI) ---");
        var services = new ServiceCollection();
        services.AddTransient<IGreeter, Greeter>();
        var provider = services.BuildServiceProvider();

        var g = provider.GetRequiredService<IGreeter>();
        Console.WriteLine(g.Greet("World"));

        // scopes
        using var scope = provider.CreateScope();
        var g2 = scope.ServiceProvider.GetRequiredService<IGreeter>();
        Console.WriteLine(g2.Greet("Scoped"));
    }
}