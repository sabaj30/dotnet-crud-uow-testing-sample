using CrudUowTest.Api.Repositories.UserServices;

namespace CrudUowTest.Api.Repositories.Uow
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
