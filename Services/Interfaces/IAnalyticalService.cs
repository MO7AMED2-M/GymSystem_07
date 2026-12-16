using GymSystem_01.ViewModel.AnalyticalModels;

namespace GymSystem_01.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
