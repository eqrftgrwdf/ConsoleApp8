namespace ConsoleApp8
{
    interface ICache<TKey, TValue>
    {
        void Set(TKey key, TValue value);
        TValue Get(TKey key);
        bool Exist(TKey key);
    }
    class MemoryCache<TKey, TValue> : ICache<TKey, TValue>
    {
        private Dictionary<TKey, TValue> cache = new Dictionary<TKey, TValue>();
        public void Set(TKey key, TValue value)
        {
            cache[key] = value;
        }
        public TValue Get(TKey key)
        {
            return cache[key];
        }
        public bool Exist(TKey key)
        {
            return cache.ContainsKey(key);
        }
    }
}