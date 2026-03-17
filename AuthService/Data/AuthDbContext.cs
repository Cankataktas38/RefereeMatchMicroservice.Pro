using AuthService.Models;

namespace AuthService.Data;

public class AuthDbContext
{
    public List<AppUser> Users { get; set; } = new()
    {
        new AppUser { Id = 1, Username = "admin", Password = "123456", Role = "Admin" },
        new AppUser { Id = 2, Username = "hakem", Password = "123456", Role = "Referee" }
    };
}
