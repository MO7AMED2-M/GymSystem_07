using GymManagement.ViewModels.SessionViewModels;

namespace GymSystem_01.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainerSelectListAsync(CancellationToken ct = default);
        Task<(bool Success, string? Error)> CreateSessionAsync(CreateSessionViewModel vm, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id, CancellationToken ct = default);
        Task<(bool Success, string? Error)> UpdateSessionAsync(int id, UpdateSessionViewModel vm, CancellationToken ct = default);
        Task<(bool Success, bool IsUpcoming)> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}