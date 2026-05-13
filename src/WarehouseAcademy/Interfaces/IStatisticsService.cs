using WAschool.ViewModels;

namespace WAschool.Interfaces;

public interface IStatisticsService
{
    Task<StatisticsViewModel> GetDashboardAsync();
}

