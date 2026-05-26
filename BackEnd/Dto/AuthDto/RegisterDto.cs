namespace BackEnd.Dto.AuthDto
{
    public record RegisterDto(string Email, string Password, string? FirstName, string? LastName);
}
