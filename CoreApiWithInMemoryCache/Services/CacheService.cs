using System.Runtime.Caching;
namespace CoreApiWithInMemoryCache.Services
{
    public class CacheService : ICacheService
    {
        ObjectCache _memoryCache = MemoryCache.Default;

        public async Task<T> GetData<T>(string key)
        {
            
                T item = (T)_memoryCache.Get(key);
                return item;
             
        }
        public bool SetData<T>(string key, T value, DateTimeOffset expirationTime)
        {
            bool res = true;
            try
            {
                if (!string.IsNullOrEmpty(key))
                {
                    _memoryCache.Set(key, value, expirationTime);
                }
            }
            catch (Exception e)
            {
                throw;
            }
            return res;
        }


    }
}
