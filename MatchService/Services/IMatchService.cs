using MatchService.DTOs;
using MatchService.Models;

namespace MatchService.Services;

public interface IMatchService
{
    Task<object> GetAllAsync();
    Match Add(MatchCreateDto dto);
}
