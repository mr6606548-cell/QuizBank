using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace QuizBank.Controllers;

[Authorize]
public class HomeController(AppDb db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Questions.CountAsync());
}
