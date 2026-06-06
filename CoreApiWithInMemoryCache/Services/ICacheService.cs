namespace CoreApiWithInMemoryCache.Services
{
    public interface ICacheService
    {
        Task<T> GetData<T>(string key);
        bool SetData<T>(string key, T value, DateTimeOffset expirationTime);


    }

}
