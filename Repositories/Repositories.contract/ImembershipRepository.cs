using Gym_Mangement_System.Entities;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct);
    }
}
