using Assignment3.Contexts;
using Assignment3.Entities;
using Assignment3.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assignment3.Repositories.Classes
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

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdatePlanAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return -1;
            }
        }
    }
}
