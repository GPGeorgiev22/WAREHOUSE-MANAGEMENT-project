namespace WAschool.ViewModels;

public class StatisticsViewModel
{
    public double HighestScore { get; set; }
    public double LowestScore { get; set; }
    public double AverageGrade { get; set; }
    public int TotalCompletedTests { get; set; }
    public double SuccessRate { get; set; }
    public List<CategorySuccessViewModel> CategorySuccessRates { get; set; } = [];
}

public class CategorySuccessViewModel
{
    public string CategoryName { get; set; } = string.Empty;
    public double SuccessRate { get; set; }
}

