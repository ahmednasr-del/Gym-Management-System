using Gym_Management_System.Entities;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
