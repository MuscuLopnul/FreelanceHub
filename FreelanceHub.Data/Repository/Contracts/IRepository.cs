namespace FreelanceHub.Data.Repository.Contracts
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> GetAllAttached();

        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> GetByIdAsync(params object[] ids);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task SaveChangesAsync();
    }
}