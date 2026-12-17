using GymManagement.ViewModels.SessionViewModels;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;

namespace GymSystem_01.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository sessionRepo;
        private readonly ITrainerRepository trainerRepo;

        public SessionService(ISessionRepository sessionRepo, ITrainerRepository trainerRepo)
        {
            this.sessionRepo = sessionRepo;
            this.trainerRepo = trainerRepo;
        }

        public async Task<(bool Success, string? Error)> CreateSessionAsync(CreateSessionViewModel vm, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetTrainerByIdAsync(vm.TrainerId, ct);
            if (trainer is null)
                return (false, "Please choose a valid trainer.");

            if (await sessionRepo.TrainerHasOverlappingSessionAsync(vm.TrainerId, vm.StartDate, vm.EndDate, ct))
                return (false, "This trainer already has a session that overlaps with this time range.");

            var session = new Session
            {
                Description = vm.Description,
                Capacity = vm.Capacity,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                TrainerId = vm.TrainerId
            };

            await sessionRepo.AddAsync(session, ct);
            return (true, null);
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await sessionRepo.GetAllWithTrainerAsync(ct);

            return sessions.Select(s => new SessionViewModel
            {
                Id = s.Id,
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                TrainerName = s.Trainer.Name
            });
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdWithTrainerAsync(id, ct);
            if (session is null) return null;

            return new SessionViewModel
            {
                Id = session.Id,
                Description = session.Description,
                Capacity = session.Capacity,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                TrainerName = session.Trainer.Name
            };
        }

        public async Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdWithTrainerAsync(id, ct);
            if (session is null) return null;

            if (session.StartDate <= DateTime.Now) return null;

            return new UpdateSessionViewModel
            {
                Id = session.Id,
                Description = session.Description,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                TrainerId = session.TrainerId
            };
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerSelectListAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);

            return trainers.Select(t => new TrainerSelectViewModel
            {
                Id = t.Id,
                Name = t.Name
            });
        }

        public async Task<(bool Success, string? Error)> UpdateSessionAsync(int id, UpdateSessionViewModel vm, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdWithTrainerAsync(id, ct);
            if (session is null) return (false, null); 

            if (session.StartDate <= DateTime.Now)
                return (false, "Only sessions that haven't started yet can be edited.");

            var trainer = await trainerRepo.GetTrainerByIdAsync(vm.TrainerId, ct);
            if (trainer is null)
                return (false, "Please choose a valid trainer.");

            if (await sessionRepo.TrainerHasOverlappingSessionAsync(vm.TrainerId, vm.StartDate, vm.EndDate, id, ct))
                return (false, "This trainer already has a session that overlaps with this time range.");

            session.Description = vm.Description;
            session.StartDate = vm.StartDate;
            session.EndDate = vm.EndDate;
            session.TrainerId = vm.TrainerId;

            await sessionRepo.UpdateAsync(session, ct);
            return (true, null);
        }
        public async Task<(bool Success, bool IsUpcoming)> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdWithTrainerAsync(id, ct);
            if (session is null) return (false, false);

            if (session.StartDate <= DateTime.Now)
                return (false, false);

            await sessionRepo.RemoveAsync(id, ct);
            return (true, true);
        }
    }
}