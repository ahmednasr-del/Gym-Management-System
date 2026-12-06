using AutoMapper;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Services.Classes
{
    public class MembershipService:IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var members = await _membershipRepository.GetAllwithMembersAndPlansAsync(ct: ct);
            
            return _mapper.Map<IEnumerable<MembershipViewModel>>(members);
        }
    }
}
