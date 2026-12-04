using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories
{
    public class MemberShipRepository : IMembershipRepository
    {
        private GymDbContext _dbcontext;
        public MemberShipRepository(GymDbContext dbcontext)
        {
            _dbcontext=dbcontext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {
            return await _dbcontext.memberShips.AnyAsync(predicate, ct);
        }
    }
}
