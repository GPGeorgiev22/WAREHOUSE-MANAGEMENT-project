using System.ComponentModel.DataAnnotations;

namespace WAschool.Models;

public class Question
{
    public int Id { get; set; }

    [Required]
    [StringLength(220)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string OptionA { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string OptionB { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string OptionC { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string OptionD { get; set; } = string.Empty;

    [Required]
    [RegularExpression("A|B|C|D")]
    public string CorrectAnswer { get; set; } = string.Empty;

    [Required]
    [RegularExpression("Easy|Medium|Hard")]
    public string Difficulty { get; set; } = DifficultyLevels.Easy;

    [Range(1, 20)]
    public int Points { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TestQuestion> TestQuestions { get; set; } = new List<TestQuestion>();
}

