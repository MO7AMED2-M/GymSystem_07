using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext context;

        public TrainerRepository(GymDbContext context): base (context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await context.Trainers
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return await context.Trainers
                .FirstOrDefaultAsync(t => t.Id == id, ct);
        }
        public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            return await context.Trainers.AnyAsync(t => t.Email == email, ct);
        }

        public async Task<bool> PhoneExistsAsync(string phone, CancellationToken ct = default)
        {
            return await context.Trainers.AnyAsync(t => t.Phone == phone, ct);
        }

        public async Task AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            await context.Trainers.AddAsync(trainer, ct);
            await context.SaveChangesAsync(ct);
        }
        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default)
        {
            return await context.Trainers
                .AnyAsync(t => t.Email == email && (excludeId == null || t.Id != excludeId), ct);
        }

        public async Task<bool> PhoneExistsAsync(string phone, int? excludeId = null, CancellationToken ct = default)
        {
            return await context.Trainers
                .AnyAsync(t => t.Phone == phone && (excludeId == null || t.Id != excludeId), ct);
        }

        public async Task UpdateAsync(Trainer trainer, CancellationToken ct = default)
        {
            context.Trainers.Update(trainer);
            await context.SaveChangesAsync(ct);
        }
        public async Task<bool> HasSessionsAsync(int id, CancellationToken ct = default)
        {
            return await context.Sessions
                .AnyAsync(s => s.TrainerId == id, ct);
        }

        public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
        {
            var trainer = await context.Trainers
                .FirstOrDefaultAsync(t => t.Id == id, ct);
            if (trainer is null) return false;

            context.Trainers.Remove(trainer);
            await context.SaveChangesAsync(ct);
            return true;
        }
    }
}