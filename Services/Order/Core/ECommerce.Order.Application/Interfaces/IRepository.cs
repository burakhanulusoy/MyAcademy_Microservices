namespace ECommerce.Order.Application.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetQueryable();//veri tabanında sorgulanabılır işlem için
        Task<List<TEntity>> GetAllAsync();
        Task<TEntity> GetByIdAsync(int id);
        Task DeleteAsync(TEntity entity);
        Task CreateAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);



    }
}
