namespace CrudUowTest.Api.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }

        public string UserName { get; set; } = null!;

        public string? Email { get; set; }

        public string Password { get; set; } = null!;
    }
}
