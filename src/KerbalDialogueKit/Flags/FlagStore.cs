using System.Collections.Generic;

namespace KerbalDialogueKit.Flags
{
    /// <summary>
    /// In-memory key-value flag store. No Unity or KSP dependencies.
    /// Persistence is handled separately by FlagScenario.
    /// </summary>
    public sealed class FlagStore
    {
        private readonly Dictionary<string, string> values = new Dictionary<string, string>();

        public string Get(string key)
        {
            values.TryGetValue(key, out var v);
            return v;
        }

        public void Set(string key, string value)
        {
            values[key] = value;
        }

        public bool Has(string key)
        {
            return values.ContainsKey(key);
        }

        public void Remove(string key)
        {
            values.Remove(key);
        }

        public void Clear()
        {
            values.Clear();
        }

        public IReadOnlyCollection<string> Keys => values.Keys;

        internal IReadOnlyDictionary<string, string> Snapshot => values;
    }
}
