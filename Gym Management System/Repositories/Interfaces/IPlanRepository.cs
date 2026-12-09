using Gym_Management_System.Entities;
using System.Linq.Expressions;

namespace Gym_Management_System.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>? predicate=null,CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id,CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
