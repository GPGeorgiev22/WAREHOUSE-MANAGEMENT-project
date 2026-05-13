using Microsoft.EntityFrameworkCore;
using WAschool.Data;
using WAschool.Interfaces;
using WAschool.ViewModels;

namespace WAschool.Services;

public class StatisticsService(ApplicationDbContext dbContext) : IStatisticsService
{
    public async Task<StatisticsViewModel> GetDashboardAsync()
    {
        var results = await dbContext.TestResults
            .Include(r => r.Test)
            .Include(r => r.Student)
            .AsNoTracking()
            .ToListAsync();

        if (results.Count == 0)
        {
            return new StatisticsViewModel();
        }

        var averageGrade = Math.Round(results.Average(r => r.Grade), 2);
        var highestScore = results.Max(r => r.Percentage);
        var lowestScore = results.Min(r => r.Percentage);
        var passed = results.Count(r => r.Grade >= 3);

        var categoryStats = await dbContext.TestQuestions
            .Include(tq => tq.Question)
            .ThenInclude(q => q!.Category)
            .Include(tq => tq.Test)
            .ThenInclude(t => t!.Results)
            .AsNoTracking()
            .GroupBy(tq => tq.Question!.Category!.Name)
            .Select(group => new CategorySuccessViewModel
            {
                CategoryName = group.Key,
                SuccessRate = Math.Round(group.SelectMany(x => x.Test!.Results)
                    .DefaultIfEmpty()
                    .Average(r => r == null || r.Grade < 3 ? 0 : 100), 2)
            })
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        return new StatisticsViewModel
        {
            HighestScore = highestScore,
            LowestScore = lowestScore,
            AverageGrade = averageGrade,
            TotalCompletedTests = results.Count,
            SuccessRate = Math.Round((double)passed / results.Count * 100, 2),
            CategorySuccessRates = categoryStats
        };
    }
}

