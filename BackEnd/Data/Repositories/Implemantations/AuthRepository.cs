using BackEnd.Data.Repositories.Interfaces;
using BackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace BackEnd.Data.Repositories.Implemantations
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _appDbContext;
        public AuthRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<User> CreateUser(User user)
        {
            _appDbContext.Users.Add(user);
            await _appDbContext.SaveChangesAsync();
            return user;
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            var role = await _appDbContext.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
            return role;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var user = await _appDbContext.Users.Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
            return user;
        }
    }
}
