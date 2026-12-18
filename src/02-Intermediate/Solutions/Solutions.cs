namespace Intermediate.Solutions;

public static class Solutions
{
    public static List<int> EvenSquaresDesc(List<int> nums) =>
        nums.Where(n => n % 2 == 0).Select(n => n * n).OrderByDescending(n => n).ToList();

    public class MyStack<T>
    {
        private readonly List<T> _items = new();
        public void Push(T item) => _items.Add(item);
        public T Pop() { var v = _items[^1]; _items.RemoveAt(_items.Count - 1); return v; }
        public T Peek() => _items[^1];
        public int Count => _items.Count;
    }

    public static async Task<int> DoubleAfter(int ms) { await Task.Delay(ms); return ms * 2; }
}