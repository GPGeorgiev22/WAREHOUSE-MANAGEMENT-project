using Microsoft.AspNetCore.Mvc;
using WAschool.Interfaces;

namespace WAschool.Controllers;

public class StatisticsController(IStatisticsService statisticsService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = await statisticsService.GetDashboardAsync();
        return View(model);
    }
}

