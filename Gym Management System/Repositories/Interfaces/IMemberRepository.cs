using Gym_Management_System.Entities;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false ,CancellationToken ct = default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now,CancellationToken ct=default);
    }
}
