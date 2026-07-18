namespace Gebula.Data.IRepositories;

public interface IRepository<TEntity>
{
    Task<TEntity> CreateAsync(TEntity entity);
    Task<TEntity> UpdateAsync(TEntity entity);
    Task<bool> DeleteAsync(Guid Id);
    Task<TEntity> GetByIdAsync(Guid Id);
    IQueryable<TEntity> GetAllAsync();
}
