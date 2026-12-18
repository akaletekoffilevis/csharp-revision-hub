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
    public static List<int> Flatten(List<List<int>> lists) => lists.SelectMany(x => x).ToList();
    public static Dictionary<char, List<string>> GroupByFirstLetter(List<string> words) =>
        words.GroupBy(w => char.ToLower(w[0])).ToDictionary(g => g.Key, g => g.ToList());
    public static char FirstUniqueChar(string s)
    {
        var counts = s.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        return s.FirstOrDefault(c => counts[c] == 1);
    }

    public class LruCache
    {
        private readonly int _cap;
        private readonly Dictionary<int, LinkedListNode<(int key, int val)>> _map = new();
        private readonly LinkedList<(int key, int val)> _list = new();
        public LruCache(int capacity) => _cap = capacity;
        public int Get(int key)
        {
            if (!_map.TryGetValue(key, out var node)) return -1;
            _list.Remove(node); _list.AddFirst(node);
            return node.Value.val;
        }
        public void Put(int key, int value)
        {
            if (_map.TryGetValue(key, out var node)) { node.Value = (key, value); _list.Remove(node); _list.AddFirst(node); return; }
            if (_map.Count >= _cap) { var last = _list.Last!; _list.RemoveLast(); _map.Remove(last.Value.key); }
            var n = _list.AddFirst((key, value)); _map[key] = n;
        }
    }

    public static async Task<T> RetryAsync<T>(Func<Task<T>> func, int maxAttempts = 3)
    {
        Exception? last = null;
        for (int i = 0; i < maxAttempts; i++)
        {
            try { return await func(); }
            catch (Exception ex) { last = ex; await Task.Delay(50); }
        }
        throw last!;
    }

    public static List<int> TopKFrequent(List<int> nums, int k) =>
        nums.GroupBy(n => n).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Take(k).Select(g => g.Key).ToList();

    public static List<int> MergeSorted(List<int> a, List<int> b)
    {
        var res = new List<int>(); int i = 0, j = 0;
        while (i < a.Count && j < b.Count) res.Add(a[i] <= b[j] ? a[i++] : b[j++]);
        while (i < a.Count) res.Add(a[i++]);
        while (j < b.Count) res.Add(b[j++]);
        return res;
    }

    public static List<int> RotateArray(List<int> nums, int k)
    {
        if (nums.Count == 0) return nums;
        k %= nums.Count;
        return nums.Skip(nums.Count - k).Concat(nums.Take(nums.Count - k)).ToList();
    }

    public static Dictionary<string, List<string>> GroupAnagrams(List<string> words) =>
        words.GroupBy(w => string.Concat(w.OrderBy(c => c))).ToDictionary(g => g.Key, g => g.ToList());
}