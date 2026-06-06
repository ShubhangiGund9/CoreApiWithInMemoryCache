
using CoreApiWithInMemoryCache.Models;
using Microsoft.EntityFrameworkCore;

namespace CoreApiWithInMemoryCache.Repository
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        CiitdatabaseContext db;
        public Repository(CiitdatabaseContext db)
        {
            this.db = db;
        }
        public async Task CreateAsync(TEntity entity)
        {
            await db.Set<TEntity>().AddAsync(entity);
            await db.SaveChangesAsync();
        }

        public void Delete(TEntity entity)
        {
            db.Set<TEntity>().Remove(entity);
            db.SaveChanges();
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await db.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity> GetByIdAsync(int Id)
        {
            return await db.Set<TEntity>().FindAsync(Id);
        }

        public void Update(TEntity entity)
        {
            db.Set<TEntity>().Update(entity);
            db.SaveChanges();
        }
    }
}
