namespace RepositoryWithUnitOfWork.Entity
{
    public class Order : IEntity
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Navigation property
        public Product Product { get; set; }
    }
}
