using Gym_Management_System.Entities;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllwithMembersAndPlansAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);

        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct);
    }
}
