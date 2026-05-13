using Microsoft.EntityFrameworkCore;
using WAschool.Data;
using WAschool.Interfaces;
using WAschool.Models;
using WAschool.ViewModels;

namespace WAschool.Services;

public class TestService(ApplicationDbContext dbContext) : ITestService
{
    public async Task<TestPageViewModel> GenerateTestAsync()
    {
        var random = new Random();
        var questions = await dbContext.Questions.AsNoTracking().ToListAsync();

        // Shuffle questions to generate different tests every time
        var selectedQuestions = questions
            .OrderBy(_ => random.Next())
            .Take(20)
            .ToList();

        var test = new Test
        {
            Name = $"Generated Test {DateTime.UtcNow:yyyyMMddHHmmss}",
            TotalPoints = selectedQuestions.Sum(q => q.Points)
        };

        dbContext.Tests.Add(test);
        await dbContext.SaveChangesAsync();

        var testQuestions = selectedQuestions
            .Select(q => new TestQuestion { TestId = test.Id, QuestionId = q.Id })
            .ToList();

        dbContext.TestQuestions.AddRange(testQuestions);
        await dbContext.SaveChangesAsync();

        return new TestPageViewModel
        {
            TestId = test.Id,
            TotalPoints = test.TotalPoints,
            Questions = selectedQuestions.Select(q => new QuestionViewModel
            {
                QuestionId = q.Id,
                Title = q.Title,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                Difficulty = q.Difficulty,
                Points = q.Points
            }).ToList()
        };
    }

    public async Task<TestResultViewModel?> SubmitTestAsync(TestSubmissionViewModel submission)
    {
        var test = await dbContext.Tests
            .Include(t => t.TestQuestions)
            .ThenInclude(tq => tq.Question)
            .FirstOrDefaultAsync(t => t.Id == submission.TestId);

        if (test is null)
        {
            return null;
        }

        var answers = submission.Answers ?? new Dictionary<int, string>();
        var totalQuestions = test.TestQuestions.Count;
        var totalPoints = test.TotalPoints;

        var correctAnswers = 0;
        var earnedPoints = 0;

        foreach (var testQuestion in test.TestQuestions)
        {
            if (testQuestion.Question is null)
            {
                continue;
            }

            if (!answers.TryGetValue(testQuestion.QuestionId, out var selectedAnswer) || string.IsNullOrWhiteSpace(selectedAnswer))
            {
                continue;
            }

            if (selectedAnswer == testQuestion.Question.CorrectAnswer)
            {
                correctAnswers++;
                earnedPoints += testQuestion.Question.Points;
            }
        }

        var wrongAnswers = totalQuestions - correctAnswers;

        // Score and grade are calculated from earned points and total points
        var percentage = totalPoints == 0 ? 0 : Math.Round((double)earnedPoints / totalPoints * 100, 2);
        var grade = CalculateGrade(percentage);

        var student = await dbContext.Students.FirstOrDefaultAsync(s => s.Email == "guest@waschool.local");
        if (student is null)
        {
            student = new Student { FullName = "Guest Student", Email = "guest@waschool.local" };
            dbContext.Students.Add(student);
            await dbContext.SaveChangesAsync();
        }

        dbContext.TestResults.Add(new TestResult
        {
            TestId = test.Id,
            StudentId = student.Id,
            EarnedPoints = earnedPoints,
            Percentage = percentage,
            Grade = grade,
            CorrectAnswers = correctAnswers,
            WrongAnswers = wrongAnswers
        });

        await dbContext.SaveChangesAsync();

        return new TestResultViewModel
        {
            TestId = test.Id,
            StudentName = student.FullName,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            WrongAnswers = wrongAnswers,
            EarnedPoints = earnedPoints,
            TotalPoints = totalPoints,
            Percentage = percentage,
            Grade = grade
        };
    }

    private static int CalculateGrade(double percentage)
    {
        if (percentage >= 90) return 6;
        if (percentage >= 75) return 5;
        if (percentage >= 60) return 4;
        if (percentage >= 45) return 3;
        return 2;
    }
}

