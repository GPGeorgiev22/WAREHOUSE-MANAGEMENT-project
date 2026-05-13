using System.ComponentModel.DataAnnotations;

namespace WAschool.Models;

public class TestResult
{
    public int Id { get; set; }

    public int TestId { get; set; }
    public Test? Test { get; set; }

    public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Range(0, 400)]
    public int EarnedPoints { get; set; }

    [Range(0, 100)]
    public double Percentage { get; set; }

    [Range(2, 6)]
    public int Grade { get; set; }

    [Range(0, 20)]
    public int CorrectAnswers { get; set; }

    [Range(0, 20)]
    public int WrongAnswers { get; set; }

    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}

