using AuthService.Models;

namespace AuthService.Repositories;

public interface IUserRepository
{
    AppUser? GetByUsernameAndPassword(string username, string password);
}
