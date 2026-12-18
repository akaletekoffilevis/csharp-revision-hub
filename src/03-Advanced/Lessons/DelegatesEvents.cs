namespace Advanced.Lessons;

public class Publisher
{
    public event EventHandler<string>? MessageSent;
    public void Send(string msg) => MessageSent?.Invoke(this, msg);
}

public static class DelegatesEvents
{
    // delegate type
    public delegate int MathOp(int a, int b);

    public static void Run()
    {
        Console.WriteLine("\n--- Delegates & events ---");
        MathOp add = (a, b) => a + b;
        MathOp mul = (a, b) => a * b;
        Console.WriteLine($"add(2,3)={add(2,3)}, mul(2,3)={mul(2,3)}");

        // Func/Action
        Func<int, int, int> f = (a, b) => a - b;
        Action<string> log = s => Console.WriteLine("LOG: " + s);
        log($"func result={f(5,2)}");

        // event
        var pub = new Publisher();
        pub.MessageSent += (s, msg) => Console.WriteLine($"Received: {msg}");
        pub.Send("Hello event!");
    }
}