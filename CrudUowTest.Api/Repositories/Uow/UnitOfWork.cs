using CrudUowTest.Api.Data;
using CrudUowTest.Api.Repositories.UserServices;

namespace CrudUowTest.Api.Repositories.Uow
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbcontext _context;

        public UnitOfWork(AppDbcontext context, IUserRepository users)
        {
            _context = context;
            Users = users;
        }

        public IUserRepository Users { get; }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
