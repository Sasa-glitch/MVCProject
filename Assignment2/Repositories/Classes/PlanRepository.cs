using Assignment2.Contexts;
using Assignment2.Entities;
using Assignment2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext Context)
        {
            _context = Context;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {

                return await _context.Plans.AsNoTracking().ToListAsync();
                
        }

        public async Task<Plan?> GetPlanById(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], ct);
        }
    }
}
