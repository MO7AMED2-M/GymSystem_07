using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.AnalyticalModels;

namespace GymSystem_01.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly IPlanRepository planRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly ITrainerRepository trainerRepository;

        public AnalyticalService(IMemberRepository memberRepository,
                                 IPlanRepository planRepository,
                                 IMembershipRepository membershipRepository,
                                 ITrainerRepository trainerRepository)
        {
            this.memberRepository = memberRepository;
            this.planRepository = planRepository;
            this.membershipRepository = membershipRepository;
            this.trainerRepository = trainerRepository;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            return new AnalyticalViewModel
            {
            //    TotalMembers = await membershipRepository.CountAsnync(null,ct),
            //    TotalTrainers = await trainerRepository.CountAsnync(),
            //    ActiveMembers = await membershipRepository
            };
        }
    }
}
