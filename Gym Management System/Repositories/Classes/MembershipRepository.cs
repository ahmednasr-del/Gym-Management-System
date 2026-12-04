using Gym_Management_System.Context;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, cancellationToken);
        }
    }
}
