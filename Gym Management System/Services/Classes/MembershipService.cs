using AutoMapper;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Memberships;

namespace Gym_Management_System.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MembershipService(IMembershipRepository membershipRepository,IMapper mapper,IPlanRepository planRepository , IMemberRepository memberRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now =DateTime.UtcNow;
            var membership = await _membershipRepository.FirstOrDefault(m => m.MemberId == memberId && m.EndDate > now,tracking:true, ct);

            if(membership is null) return false;

            int affected;
            if(membership.StartDate > now)
            {
                affected = await _membershipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;

                affected = await _membershipRepository.UpdateAsync(ct);
            }
            return affected > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipvViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct)) return false;

            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var now = DateTime.UtcNow;

            var startDate = model.StartDate ?? now;

            if (startDate.Date < now.Date)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);

            if(latestEndDate.HasValue &&  startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var entity = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _membershipRepository.AddAsync(entity, ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var members = await _membershipRepository.GetAllwithMembersAndPlansAsync(ct: ct);
            
            return _mapper.Map<IEnumerable<MembershipViewModel>>(members);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
           var now = DateTime.UtcNow;
            var members = await _memberRepository.GetAllAsync(ct: ct);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(p=>p.IsActive,ct:ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
