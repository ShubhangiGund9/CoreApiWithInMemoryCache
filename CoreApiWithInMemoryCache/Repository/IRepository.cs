namespace CoreApiWithInMemoryCache.Repository
{
    public interface IRepository<TEntity> where TEntity:class
    {
        Task CreateAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<List<TEntity>> GetAllAsync();
        Task<TEntity> GetByIdAsync(int Id);
    }
}
