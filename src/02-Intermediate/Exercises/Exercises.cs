namespace Intermediate.Exercises;

public static class Exercises
{
    // 1. Given a list of ints, return only even numbers squared, sorted desc.
    public static List<int> EvenSquaresDesc(List<int> nums) => new(); // TODO

    // 2. Implement a generic Stack<T> with Push/Pop/Peek/Count.
    public class MyStack<T>
    {
        public void Push(T item) { } // TODO
        public T Pop() => default!; // TODO
        public T Peek() => default!; // TODO
        public int Count => 0; // TODO
    }

    // 3. Async: delay ms then return ms*2.
    public static async Task<int> DoubleAfter(int ms) => 0; // TODO
}

public static class ExerciseRunner
{
    public static async Task RunAll()
    {
        Console.WriteLine("\n--- Intermediate exercises ---");
        var r1 = Exercises.EvenSquaresDesc(new List<int> { 1, 2, 3, 4 });
        Console.WriteLine($"EvenSquaresDesc: {string.Join(",", r1)} (expected 16,4)");

        var st = new Exercises.MyStack<int>();
        st.Push(1); st.Push(2);
        Console.WriteLine($"Peek={st.Peek()}, Count={st.Count} (expected 2,2)");
        Console.WriteLine($"Pop={st.Pop()}, Count={st.Count} (expected 2,1)");

        Console.WriteLine($"DoubleAfter(50)={await Exercises.DoubleAfter(50)} (expected 100)");
    }
}