namespace CrudUowTest.Api.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;
    }
}
