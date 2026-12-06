using Gym_Management_System.Entities;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IMembershipService
    {
        public Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
