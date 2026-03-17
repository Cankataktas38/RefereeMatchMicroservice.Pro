using AuthService.DTOs;

namespace AuthService.Services;

public interface IAuthService
{
    object? Login(LoginDto dto);
}
