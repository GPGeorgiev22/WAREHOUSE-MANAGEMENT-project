using System.ComponentModel.DataAnnotations;

namespace WAschool.ViewModels;

public class TestPageViewModel
{
    public int TestId { get; set; }
    public int TotalPoints { get; set; }
    public List<QuestionViewModel> Questions { get; set; } = [];
}

public class QuestionViewModel
{
    public int QuestionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public int Points { get; set; }
}

public class TestSubmissionViewModel
{
    [Required]
    public int TestId { get; set; }

    public Dictionary<int, string> Answers { get; set; } = [];
}

public class TestResultViewModel
{
    public int TestId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }
    public int EarnedPoints { get; set; }
    public int TotalPoints { get; set; }
    public double Percentage { get; set; }
    public int Grade { get; set; }
}

