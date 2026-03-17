using AuthService.Data;
using AuthService.Models;

namespace AuthService.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _context;

    public UserRepository(AuthDbContext context)
    {
        _context = context;
    }

    public AppUser? GetByUsernameAndPassword(string username, string password)
    {
        return _context.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
    }
}
