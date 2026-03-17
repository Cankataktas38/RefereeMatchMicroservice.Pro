using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using MatchService.DTOs;
using MatchService.Models;
using MatchService.Repositories;

namespace MatchService.Services;

public class MatchManager : IMatchService
{
    private readonly IMatchRepository _repository;
    private readonly IDistributedCache _cache;

    public MatchManager(IMatchRepository repository, IDistributedCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<object> GetAllAsync()
    {
        const string cacheKey = "matches";
        var cached = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cached))
        {
            var cachedMatches = JsonSerializer.Deserialize<List<Match>>(cached);
            return new { source = "redis-cache", data = cachedMatches };
        }

        var matches = _repository.GetAll();
        var json = JsonSerializer.Serialize(matches);

        await _cache.SetStringAsync(cacheKey, json, new DistributedCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(5)
        });

        return new { source = "in-memory", data = matches };
    }

    public Match Add(MatchCreateDto dto)
    {
        var match = new Match
        {
            Id = dto.Id,
            HomeTeam = dto.HomeTeam,
            AwayTeam = dto.AwayTeam,
            MatchDate = dto.MatchDate,
            RefereeName = dto.RefereeName
        };

        return _repository.Add(match);
    }
}
