using RefereeService.DTOs;
using RefereeService.Models;
using RefereeService.Repositories;

namespace RefereeService.Services;

public class RefereeManager : IRefereeService
{
    private readonly IRefereeRepository _repository;

    public RefereeManager(IRefereeRepository repository)
    {
        _repository = repository;
    }

    public List<Referee> GetAll()
    {
        return _repository.GetAll();
    }

    public Referee Add(RefereeCreateDto dto)
    {
        var referee = new Referee
        {
            Id = dto.Id,
            Name = dto.Name,
            Category = dto.Category
        };

        return _repository.Add(referee);
    }
}
