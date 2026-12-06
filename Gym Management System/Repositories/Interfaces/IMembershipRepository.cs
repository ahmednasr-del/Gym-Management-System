using Gym_Management_System.Entities;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllwithMembersAndPlansAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
    }
}
