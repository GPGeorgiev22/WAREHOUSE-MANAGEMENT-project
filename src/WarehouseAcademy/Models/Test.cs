using System.ComponentModel.DataAnnotations;

namespace WAschool.Models;

public class Test
{
    public int Id { get; set; }

    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Range(0, 400)]
    public int TotalPoints { get; set; }

    public ICollection<TestQuestion> TestQuestions { get; set; } = new List<TestQuestion>();
    public ICollection<TestResult> Results { get; set; } = new List<TestResult>();
}

