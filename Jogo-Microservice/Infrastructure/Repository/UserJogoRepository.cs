using Domain.Entity;
using Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class UserJogoRepository : EFRepository<UserJogo>, IUserJogoRepository
    {
        public UserJogoRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IList<UserJogo>> GetByEmail(string email)
        {
            return await _dbSet.Where(userJogo => userJogo.Email == email).Include(userJogo => userJogo.Jogo).ToListAsync();
        }
    }
}
