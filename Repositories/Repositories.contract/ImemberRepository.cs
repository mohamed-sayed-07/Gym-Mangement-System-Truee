using Gym_Mangement_System.Entities;
namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id, DateTime now,CancellationToken ct = default);

    }
}
