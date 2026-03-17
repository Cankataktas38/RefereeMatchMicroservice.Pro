using RefereeService.Models;

namespace RefereeService.Repositories;

public interface IRefereeRepository
{
    List<Referee> GetAll();
    Referee Add(Referee referee);
}
