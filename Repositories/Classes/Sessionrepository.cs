using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01.Repositories.Classes
{
    public class SessionRepository :  GenericRepository<Session> ,ISessionRepository
    {
        private readonly GymDbContext context;

        public SessionRepository(GymDbContext context) : base (context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await context.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderBy(s => s.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await context.Sessions
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }
        public async Task<bool> TrainerHasOverlappingSessionAsync(int trainerId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return await context.Sessions
                .AnyAsync(s => s.TrainerId == trainerId
                            && s.StartDate < end
                            && start < s.EndDate, ct);
        }

        public async Task AddAsync(Session session, CancellationToken ct = default)
        {
            await context.Sessions.AddAsync(session, ct);
            await context.SaveChangesAsync(ct);
        }

        public async Task<bool> IsUpcomingAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return await context.Sessions
                .AnyAsync(s => s.Id == id && s.StartDate > now, ct);
        }

        public async Task<bool> TrainerHasOverlappingSessionAsync(int trainerId, DateTime start, DateTime end, int excludeSessionId, CancellationToken ct = default)
        {
            return await context.Sessions
                .AnyAsync(s => s.TrainerId == trainerId
                            && s.Id != excludeSessionId
                            && s.StartDate < end
                            && start < s.EndDate, ct);
        }

        public async Task<bool> UpdateAsync(Session session, CancellationToken ct = default)
        {
            context.Sessions.Update(session);
            await context.SaveChangesAsync(ct);
            return true;
        }
        public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
        {
            var session = await context.Sessions
                .FirstOrDefaultAsync(s => s.Id == id, ct);
            if (session is null) return false;

            context.Sessions.Remove(session);
            await context.SaveChangesAsync(ct);
            return true;
        }
    }
}