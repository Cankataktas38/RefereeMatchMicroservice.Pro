using Microsoft.AspNetCore.Mvc;
using MatchService.DTOs;
using MatchService.Services;

namespace MatchService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchController : ControllerBase
{
    private readonly IMatchService _matchService;

    public MatchController(IMatchService matchService)
    {
        _matchService = matchService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _matchService.GetAllAsync();
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Add(MatchCreateDto dto)
    {
        var result = _matchService.Add(dto);
        return Ok(result);
    }
}
