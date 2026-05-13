using Microsoft.AspNetCore.Mvc;
using WAschool.Interfaces;

namespace WAschool.Controllers;

public class LessonsController(ILessonService lessonService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lessons = await lessonService.GetAllAsync();
        return View(lessons);
    }

    public async Task<IActionResult> Details(int id)
    {
        var lesson = await lessonService.GetByIdAsync(id);
        if (lesson is null)
        {
            return NotFound();
        }

        return View(lesson);
    }
}

