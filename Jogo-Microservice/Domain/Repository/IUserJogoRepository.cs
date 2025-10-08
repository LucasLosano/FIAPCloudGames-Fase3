using Domain.Entity;

namespace Domain.Repository
{
    public interface IUserJogoRepository : IRepository<UserJogo>
    {
        Task<IList<UserJogo>> GetByEmail(string email);
    }
}
