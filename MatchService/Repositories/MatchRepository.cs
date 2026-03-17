using MatchService.Data;
using MatchService.Models;

namespace MatchService.Repositories;

public class MatchRepository : IMatchRepository
{
    private readonly MatchDbContext _context;

    public MatchRepository(MatchDbContext context)
    {
        _context = context;
    }

    public List<Match> GetAll()
    {
        return _context.Matches;
    }

    public Match Add(Match match)
    {
        _context.Matches.Add(match);
        return match;
    }
}
