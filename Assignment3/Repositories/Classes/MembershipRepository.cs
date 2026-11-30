using Assignment3.Contexts;
using Assignment3.Entities;
using Assignment3.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Assignment3.Repositories.Classes
{
    public class MembershipRepository: IMembershipRepository
    {
        private readonly GymDbContext _context;
        public MembershipRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Memberships.AnyAsync(predicate, ct);
        }
    }
}
