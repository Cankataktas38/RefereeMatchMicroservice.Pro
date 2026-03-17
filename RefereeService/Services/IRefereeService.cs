using RefereeService.DTOs;
using RefereeService.Models;

namespace RefereeService.Services;

public interface IRefereeService
{
    List<Referee> GetAll();
    Referee Add(RefereeCreateDto dto);
}
