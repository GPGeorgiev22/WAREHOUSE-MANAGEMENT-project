using System.ComponentModel.DataAnnotations;

namespace WAschool.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
}

