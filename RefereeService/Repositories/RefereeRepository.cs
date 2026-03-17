using RefereeService.Data;
using RefereeService.Models;

namespace RefereeService.Repositories;

public class RefereeRepository : IRefereeRepository
{
    private readonly RefereeDbContext _context;

    public RefereeRepository(RefereeDbContext context)
    {
        _context = context;
    }

    public List<Referee> GetAll()
    {
        return _context.Referees;
    }

    public Referee Add(Referee referee)
    {
        _context.Referees.Add(referee);
        return referee;
    }
}
