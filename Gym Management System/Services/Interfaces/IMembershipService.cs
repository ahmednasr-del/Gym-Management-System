using Gym_Management_System.Entities;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IMembershipService
    {
        public Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipvViewModel model, CancellationToken ct = default);

        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
