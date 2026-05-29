using CrudUowTest.Api.Data;
using CrudUowTest.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudUowTest.Api.Repositories.UserServices
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbcontext;
        public UserRepository(AppDbContext appDbcontext)
        {
            _dbcontext = appDbcontext;
        }


        public async Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbcontext.Users.ToListAsync(cancellationToken);
        }

        public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbcontext.Users.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            await _dbcontext.Users.AddAsync(user, cancellationToken);
        }

        public void Update(User user)
        {
            _dbcontext.Users.Update(user);
        }

        public void Delete(User user)
        {
            _dbcontext.Users.Remove(user);
        }
    }
}
