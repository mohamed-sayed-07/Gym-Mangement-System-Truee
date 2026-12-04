using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.MemberVms;

namespace Gym_Mangement_System.Services.classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _MemberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _MemberRepository = memberRepository;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members=await _MemberRepository.GetAllMembersAsync(ct);
            var membersViewModel = members.Select(m => new MemberViewModel
            {
                id = m.Id,
                name = m.Name,
                Email = m.Email,
                Phone = m.PhoneNumber,
                Gender = m.gender.ToString()
            });
            return membersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberid, CancellationToken ct = default)
        {
            var Now= DateTime.Now;
          var member= await _MemberRepository.GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(memberid, Now, ct);
            if (member == null)
            {
                return null;
            }
            var memberDetailsViewmodel = new MemberDetailsViewModel()
            {
                id = member.Id,
                name = member.Name,
                Email = member.Email,
                Phone = member.PhoneNumber,
                Gender = member.gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.address.BuildingNumber}-{member.address.Street}- {member.address.City}",
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
                MemberShipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MemberShipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MemberShipstatus = member.MemberSubscriptions.FirstOrDefault()?.Status
            };
            return memberDetailsViewmodel;
        }
       
    }
}
