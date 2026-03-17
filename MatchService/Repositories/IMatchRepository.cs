using MatchService.Models;

namespace MatchService.Repositories;

public interface IMatchRepository
{
    List<Match> GetAll();
    Match Add(Match match);
}
