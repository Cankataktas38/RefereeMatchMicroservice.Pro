using Microsoft.AspNetCore.Mvc;
using RefereeService.DTOs;
using RefereeService.Services;

namespace RefereeService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RefereeController : ControllerBase
{
    private readonly IRefereeService _refereeService;

    public RefereeController(IRefereeService refereeService)
    {
        _refereeService = refereeService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_refereeService.GetAll());
    }

    [HttpPost]
    public IActionResult Add(RefereeCreateDto dto)
    {
        return Ok(_refereeService.Add(dto));
    }
}
