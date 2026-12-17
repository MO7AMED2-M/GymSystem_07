using GymSystem_01.Entities;

namespace GymSystem_01.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);

        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);
        Task<bool> TrainerHasOverlappingSessionAsync(int trainerId, DateTime start, DateTime end, CancellationToken ct = default);
        Task AddAsync(Session session, CancellationToken ct = default);
        Task<bool> IsUpcomingAsync(int id, CancellationToken ct = default);
        Task<bool> TrainerHasOverlappingSessionAsync(int trainerId, DateTime start, DateTime end, int excludeSessionId, CancellationToken ct = default);
        Task<bool> UpdateAsync(Session session, CancellationToken ct = default);
        Task<bool> RemoveAsync(int id, CancellationToken ct = default);
    }
}