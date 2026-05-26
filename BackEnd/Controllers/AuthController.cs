using BackEnd.Dto.AuthDto;
using BackEnd.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var user = await authService.RegisterAsync(dto);
                return Ok(new { Message = "Аккаунт створено", Email = dto.Email });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var authResponse = await authService.LoginAsync(dto);
            if (authResponse == null)
                return Unauthorized(new { Message = "Невірний email або пароль" });
            return Ok(authResponse);
        }
        [Authorize]
        [HttpGet("test")]
        public async Task<IActionResult> AuthorizeTest()
        {
            return Ok(new { Message = "Authorized" });
        }
    }
}
