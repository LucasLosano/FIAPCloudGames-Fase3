using Domain.Entity;

namespace Domain.Repository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetUserByEmailESenha(string email, string senha);
    }
}
