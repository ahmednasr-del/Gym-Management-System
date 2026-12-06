using Gym_Management_System.Context;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class MembershipRepository :GenericRepository<Membership> ,IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext):base(dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<List<Membership>> GetAllwithMembersAndPlansAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking().Include(m => m.Plan).Include(m => m.Member);
            if(predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(d => d.StartDate).ToListAsync();
        }
    }
}
