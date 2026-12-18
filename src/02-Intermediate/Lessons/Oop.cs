namespace Intermediate.Lessons;

public abstract class Shape
{
    public abstract double Area();
    public virtual string Describe() => $"Shape area={Area():F2}";
}

public class Circle : Shape
{
    public double Radius { get; }
    public Circle(double r) => Radius = r;
    public override double Area() => Math.PI * Radius * Radius;
}

public class Rectangle : Shape
{
    public double W { get; } public double H { get; }
    public Rectangle(double w, double h) { W = w; H = h; }
    public override double Area() => W * H;
    public override string Describe() => $"Rectangle {W}x{H} area={Area():F2}";
}

public static class Oop
{
    public static void Run()
    {
        Console.WriteLine("\n--- OOP: inheritance, polymorphism ---");
        Shape[] shapes = { new Circle(2), new Rectangle(3, 4) };
        foreach (var s in shapes) Console.WriteLine(s.Describe());

        // sealed / record example
        Console.WriteLine("is Circle Shape? " + (shapes[0] is Shape));
    }
}