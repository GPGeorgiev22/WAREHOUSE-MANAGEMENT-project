using WAschool.ViewModels;

namespace WAschool.Interfaces;

public interface ITestService
{
    Task<TestPageViewModel> GenerateTestAsync();
    Task<TestResultViewModel?> SubmitTestAsync(TestSubmissionViewModel submission);
}

