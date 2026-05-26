using System.Net.Http.Json;
using BackEnd.Dto.AuthDto;

namespace FrontEnd.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private string? _token;
        private string? _userEmail;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public bool IsUserLoggedIn() => !string.IsNullOrEmpty(_token);
        public string? GetToken() => _token;
        public string? GetUserEmail() => _userEmail;

        public async Task<AuthResult> LoginAsync(LoginDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Auth/login", dto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponseData>();
                    if (result != null)
                    {
                        _token = result.Token;
                        _userEmail = result.Email;

                        _http.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

                        return new AuthResult { IsSuccess = true };
                    }
                }
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    return new AuthResult { IsSuccess = false, ErrorMessage = "Невірний email або пароль" };
                return new AuthResult { IsSuccess = false, ErrorMessage = "Помилка авторизації" };
            }
            catch (Exception ex)
            {
                return new AuthResult { IsSuccess = false, ErrorMessage = $"Сервер недоступний: {ex.Message}" };
            }
        }
        public async Task<AuthResult> RegisterAsync(RegisterDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/Auth/register", dto);
                if (response.IsSuccessStatusCode)
                    return new AuthResult { IsSuccess = true };
                var errorData = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return new AuthResult { IsSuccess = false, ErrorMessage = errorData?.Message ?? "Помилка реєстрації" };
            }
            catch (Exception ex)
            {
                return new AuthResult { IsSuccess = false, ErrorMessage = $"Сервер недоступний: {ex.Message}" };
            }
        }

        public bool IsInRole(string role)
        {
            var token = GetToken();
            if (string.IsNullOrEmpty(token)) return false;
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token) as System.IdentityModel.Tokens.Jwt.JwtSecurityToken;
            if (jsonToken == null)
                return false;
            var roleClaims = jsonToken.Claims
                .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role || c.Type == "role")
                .Select(c => c.Value);
            return roleClaims.Contains(role);
        }

        public void Logout()
        {
            _token = null;
            _userEmail = null;
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public class AuthResult
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
    }

    public class LoginResponseData
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}