using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.AnalyticalModels;

namespace GymSystem_01.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly IPlanRepository planRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMembershipRepository membershipRepository;

        public AnalyticalService(IMemberRepository memberRepository,
                                 IPlanRepository planRepository,
                                 ISessionRepository sessionRepository,
                                 ITrainerRepository trainerRepository,
                                 IMembershipRepository membershipRepository)
        {
            this.memberRepository = memberRepository;
            this.planRepository = planRepository;
            this.sessionRepository = sessionRepository;
            this.trainerRepository = trainerRepository;
            this.membershipRepository = membershipRepository;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var activePlans = await planRepository.GetAllAsync(P => P.IsActive, ct);
            return new AnalyticalViewModel
            {

                TotalMembers = await memberRepository.CountAsnync(null, ct),
                TotalTrainers = await trainerRepository.CountAsnync(null, ct),
                ActiveMembers = await memberRepository.CountAsnync(M => M.MemberSubscription.Any(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now)),
                UpcomingSessions = await sessionRepository.CountAsnync(S => S.StartDate > DateTime.Now),
                OngoingSessions = await sessionRepository.CountAsnync(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now),
                CompletedSessions = await sessionRepository.CountAsnync(S => S.EndDate <= DateTime.Now),
                ActivePlans = activePlans.Count()

            };
        }
    }
}
