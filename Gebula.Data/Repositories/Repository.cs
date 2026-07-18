using Gebula.Data.Context;
using Gebula.Data.IRepositories;
using Gebula.Domain.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Gebula.Data.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : Auditable
{
    private AppDbContext dbContext;
    private readonly DbSet<TEntity> dbSet;

    public Repository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
        this.dbSet = dbContext.Set<TEntity>();
    }
    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        await dbSet.AddAsync(entity);
        await dbContext.SaveChangesAsync();

        return entity;
    }

    public async Task<bool> DeleteAsync(Guid Id)
    {
        var user = await dbSet.FirstOrDefaultAsync(e => e.Id == Id);
        dbContext.Remove(user);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public IQueryable<TEntity> GetAllAsync()
    {
        return dbSet;
    }

    public async Task<TEntity> GetByIdAsync(Guid Id)
    {
        return await dbSet.FirstOrDefaultAsync(e => e.Id == Id);
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        var user = await dbSet.FirstOrDefaultAsync(e => e.Id == entity.Id);
        dbContext.Entry(user).CurrentValues.SetValues(entity);
        dbSet.Update(user);
        await dbContext.SaveChangesAsync();
        return user;
    }
}
