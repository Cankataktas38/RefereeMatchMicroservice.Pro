using MatchService.Models;

namespace MatchService.Data;

public class MatchDbContext
{
    public List<Match> Matches { get; set; } = new()
    {
        new Match { Id = 1, HomeTeam = "Demirspor", AwayTeam = "Gaziosmanpaşaspor", MatchDate = "2026-03-21", RefereeName = "Nazım Çağatay Arslan" },
        new Match { Id = 2, HomeTeam = "Kayserispor U18", AwayTeam = "Talasgücü", MatchDate = "2026-03-22", RefereeName = "Haydar Cankat Aktaş" }
    };
}
