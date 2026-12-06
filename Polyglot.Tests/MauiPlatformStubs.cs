namespace Polyglot.Tests.Stubs;

public static class TestMainThread
{
    public static Queue<Action> Pending { get; } = new();

    public static void BeginInvokeOnMainThread(Action action) => Pending.Enqueue(action);
}

public static class TestPreferences
{
    public static PreferencesStore Default { get; } = new();

    public sealed class PreferencesStore
    {
        private readonly Dictionary<string, string> _values = new();

        public string Get(string key, string defaultValue) => _values.GetValueOrDefault(key, defaultValue);

        public bool ContainsKey(string key) => _values.ContainsKey(key);

        public void Set(string key, string value) => _values[key] = value;

        public void Remove(string key) => _values.Remove(key);

        public void Clear() => _values.Clear();
    }
}
