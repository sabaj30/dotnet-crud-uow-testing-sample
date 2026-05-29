using CrudUowTest.Api.Entities;

namespace CrudUowTest.Api.Repositories.UserServices
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task AddAsync(User user, CancellationToken cancellationToken = default);

        void Update(User user);

        void Delete(User user);
    }
}
