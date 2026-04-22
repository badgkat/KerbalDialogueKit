using KerbalDialogueKit.Flags;
using Xunit;

namespace KerbalDialogueKit.Tests
{
    public class FlagStoreTests
    {
        [Fact]
        public void GetReturnsNullForUnsetFlag()
        {
            var store = new FlagStore();
            Assert.Null(store.Get("missing"));
        }

        [Fact]
        public void SetAndGetRoundTrip()
        {
            var store = new FlagStore();
            store.Set("mood", "Enthusiastic");
            Assert.Equal("Enthusiastic", store.Get("mood"));
        }

        [Fact]
        public void SetOverwritesExistingValue()
        {
            var store = new FlagStore();
            store.Set("mood", "Neutral");
            store.Set("mood", "Frustrated");
            Assert.Equal("Frustrated", store.Get("mood"));
        }

        [Fact]
        public void HasReturnsTrueForSetFlag()
        {
            var store = new FlagStore();
            store.Set("k", "v");
            Assert.True(store.Has("k"));
        }

        [Fact]
        public void HasReturnsFalseForUnsetFlag()
        {
            var store = new FlagStore();
            Assert.False(store.Has("missing"));
        }

        [Fact]
        public void RemoveDeletesFlag()
        {
            var store = new FlagStore();
            store.Set("k", "v");
            store.Remove("k");
            Assert.False(store.Has("k"));
            Assert.Null(store.Get("k"));
        }

        [Fact]
        public void RemoveOfUnsetFlagIsNoOp()
        {
            var store = new FlagStore();
            store.Remove("missing");  // Should not throw
        }

        [Fact]
        public void ClearRemovesAllFlags()
        {
            var store = new FlagStore();
            store.Set("a", "1");
            store.Set("b", "2");
            store.Clear();
            Assert.False(store.Has("a"));
            Assert.False(store.Has("b"));
        }

        [Fact]
        public void KeysReturnsAllSetKeys()
        {
            var store = new FlagStore();
            store.Set("a", "1");
            store.Set("b", "2");
            var keys = store.Keys;
            Assert.Contains("a", keys);
            Assert.Contains("b", keys);
            Assert.Equal(2, keys.Count);
        }
    }
}
