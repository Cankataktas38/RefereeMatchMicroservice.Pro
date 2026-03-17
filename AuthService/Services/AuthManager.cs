using AuthService.DTOs;
using AuthService.Repositories;

namespace AuthService.Services;

public class AuthManager : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public object? Login(LoginDto dto)
    {
        var user = _userRepository.GetByUsernameAndPassword(dto.Username, dto.Password);
        if (user is null)
            return null;

        return new
        {
            message = "Giriş başarılı",
            token = "demo-jwt-token-for-cv-project",
            username = user.Username,
            role = user.Role
        };
    }
}
