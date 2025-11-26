using RepositoryWithUnitOfWork.Entity;

namespace RepositoryWithUnitOfWork.Data
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> Products { get; }
        IRepository<Order> Orders { get; }
        Task<int> SaveAsync();
    }
}
