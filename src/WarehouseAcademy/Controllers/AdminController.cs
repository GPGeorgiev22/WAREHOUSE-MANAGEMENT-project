using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WAschool.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult Questions() => View();
    public IActionResult Lessons() => View();
    public IActionResult Students() => View();
}
