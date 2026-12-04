using AutoMapper;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;

namespace Gym_Management_System.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
           var members = await _memberRepository.GetAllAsync(ct);

            var viewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return viewModel;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int memberId, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now,ct);

            if (member is null) return null;

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.Memberships.FirstOrDefault();

            if(membership is not null)
            {
                viewModel.MembershipStatus = membership.Status;
            }
            return viewModel;
        }
    }
}
