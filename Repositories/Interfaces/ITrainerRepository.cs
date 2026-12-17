using GymSystem_01.Entities;

namespace GymSystem_01.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
        Task<bool> PhoneExistsAsync(string phone, CancellationToken ct = default);
        Task AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default);
        Task<bool> PhoneExistsAsync(string phone, int? excludeId = null, CancellationToken ct = default);
        Task UpdateAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int id, CancellationToken ct = default);
        Task<bool> RemoveAsync(int id, CancellationToken ct = default);
    }
}