
using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Microsoft.EntityFrameworkCore;
namespace Gym_Mangement_System.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private  readonly GymDbContext _dbcontext;

        public MemberRepository(GymDbContext dbcontext) 
        {
            _dbcontext = dbcontext;
        }


        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Set<Member>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id,DateTime Now, CancellationToken ct = default)
        {
        return await  
                _dbcontext.Set<Member>().AsNoTracking()
                .Include(m => m.MemberSubscriptions.
                Where(ms=>ms.EndDate> Now).
                OrderBy(ms=>ms.StartDate).Take(1)).
                ThenInclude(p=>p.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
