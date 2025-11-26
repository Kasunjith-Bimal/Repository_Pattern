namespace RepositoryWithUnitOfWork.Entity
{
    public class Product : IEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        // Navigation - One product can have many orders
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
