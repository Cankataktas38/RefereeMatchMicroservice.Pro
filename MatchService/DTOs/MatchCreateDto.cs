namespace MatchService.DTOs;

public class MatchCreateDto
{
    public int Id { get; set; }
    public string HomeTeam { get; set; } = string.Empty;
    public string AwayTeam { get; set; } = string.Empty;
    public string MatchDate { get; set; } = string.Empty;
    public string RefereeName { get; set; } = string.Empty;
}
