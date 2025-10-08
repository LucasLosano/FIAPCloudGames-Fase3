using Domain.Entity;
using Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class UserRepository : EFRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User> GetUserByEmailESenha(string email, string senha)
        {

            return await _dbSet.FirstOrDefaultAsync(entity => entity.Email == email && entity.Senha == senha);
        }
    }
}
