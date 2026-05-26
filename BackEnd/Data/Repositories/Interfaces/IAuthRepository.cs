using BackEnd.Models;

namespace BackEnd.Data.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<User> CreateUser(User user);
        Task<User?> GetUserByEmailAsync(string email);
        Task<Role?> GetRoleByNameAsync(string roleName);
    }
}
