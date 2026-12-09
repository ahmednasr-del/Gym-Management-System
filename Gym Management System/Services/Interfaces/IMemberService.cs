using Gym_Management_System.Entities;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int memberId,CancellationToken ct);

        Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);

        Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model,CancellationToken ct = default);

        Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default);

      
    }
}
