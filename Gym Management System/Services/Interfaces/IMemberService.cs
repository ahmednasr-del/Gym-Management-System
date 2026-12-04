using Gym_Management_System.ViewModels.Members;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int memberId,CancellationToken ct);
    }
}
