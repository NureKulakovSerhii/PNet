using BackEnd.Data.Repositories.Interfaces;
using BackEnd.Dto.AuthDto;
using BackEnd.Models;
using BackEnd.Services.Interfaces;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace BackEnd.Services.Implementations
{
    public class AuthService(IAuthRepository authRepository, IConfiguration configuration) : IAuthService
    {
        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await authRepository.GetUserByEmailAsync(loginDto.Email);
            if (user == null)
                return null;
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password);
            if (!isPasswordValid)
                return null;
            string token = GenerateJwtToken(user);
            return new AuthResponseDto(token, user.Email);
        }
        public async Task<User> RegisterAsync(RegisterDto registerDto)
        {
            var emailChecker = new EmailAddressAttribute();
            if (!emailChecker.IsValid(registerDto.Email))
                throw new ArgumentException("Invalid email format");
            var passwordRegex = new Regex(@"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[\W_]).{8,}$");
            if (!passwordRegex.IsMatch(registerDto.Password))
                throw new ArgumentException("Password must be 8 symbols or more, with at least one letter, num and symbol");
            var existingUser = await authRepository.GetUserByEmailAsync(registerDto.Email);
            if (existingUser != null)
                throw new Exception("User already exists");
            var hashPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            var user = new User
            {
                Email = registerDto.Email,
                Password = hashPassword,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
            };
            var defaultRole = await authRepository.GetRoleByNameAsync("User");
            if (defaultRole == null)
                throw new Exception("Default role not found");
            user.UserRoles.Add(new UserRole { Role = defaultRole, User = user });
            await authRepository.CreateUser(user);
            return user;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSetitngs = configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetitngs["SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FirstName!),
                new Claim(ClaimTypes.Surname, user.LastName!),
            };
            foreach(var userRole in user.UserRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }
            var token = new JwtSecurityToken(
                issuer: jwtSetitngs["Issuer"],
                audience: jwtSetitngs["Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
