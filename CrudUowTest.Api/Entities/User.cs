namespace CrudUowTest.Api.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string UserName { get; set; } = null!;

        public string? Email { get; set; }

        public string Password { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
