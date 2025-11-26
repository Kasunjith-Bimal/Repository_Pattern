using RepositoryWithUnitOfWork.Entity;

namespace RepositoryWithUnitOfWork.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Products = new Repository<Product>(_context);
            Orders = new Repository<Order>(_context);
        }
        public IRepository<Product> Products { get; }

        public IRepository<Order> Orders { get; }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
