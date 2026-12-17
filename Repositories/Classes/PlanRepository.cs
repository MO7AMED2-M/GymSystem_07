using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.ViewModel.MembershipViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>,IPlanRepository
    {
        private readonly GymDbContext dbContext;

        public PlanRepository(GymDbContext dbContext) : base (dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? exp ,CancellationToken ct = default)
        {
            return exp is null ?
                await dbContext.Plans.AsNoTracking().ToListAsync(ct)
                : 
                await dbContext.Plans.AsNoTracking().Where(exp).ToListAsync(ct);
        }

        

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id], cancellationToken:ct);
        }

        public async Task<int> UdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
