using GymSystem_01.Entities;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? exp ,CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UdateAsync(CancellationToken ct = default);

    }
}
