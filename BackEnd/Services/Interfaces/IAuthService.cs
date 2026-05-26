using BackEnd.Dto.AuthDto;
using BackEnd.Models;

namespace BackEnd.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    }
}
