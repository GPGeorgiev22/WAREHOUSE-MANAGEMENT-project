using Microsoft.AspNetCore.Mvc;
using WAschool.Interfaces;
using WAschool.ViewModels;

namespace WAschool.Controllers;

public class TestController(ITestService testService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await testService.GenerateTestAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(TestSubmissionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Invalid test submission. Please try again.";
            return RedirectToAction(nameof(Index));
        }

        if (model.Answers.Count == 0 || model.Answers.Any(a => string.IsNullOrWhiteSpace(a.Value)))
        {
            TempData["ErrorMessage"] = "Please answer all questions before submitting the test.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var result = await testService.SubmitTestAsync(model);
            if (result is null)
            {
                TempData["ErrorMessage"] = "The selected test was not found. Please generate a new one.";
                return RedirectToAction(nameof(Index));
            }

            return View("Result", result);
        }
        catch
        {
            TempData["ErrorMessage"] = "Something went wrong while submitting your test. Please try again.";
            return RedirectToAction(nameof(Index));
        }
    }
}

