using RefereeService.Models;

namespace RefereeService.Data;

public class RefereeDbContext
{
    public List<Referee> Referees { get; set; } = new()
    {
        new Referee { Id = 1, Name = "Nazım Çağatay Arslan", Category = "İl Hakemi" },
        new Referee { Id = 2, Name = "Dilber Sıla Başıaçık", Category = "İl Hakemi" },
        new Referee { Id = 3, Name = "Haydar Cankat Aktaş", Category = "Aday Hakem" }
    };
}
