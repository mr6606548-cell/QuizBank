using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace QuizBank.Controllers;

[Authorize]
public class QuestionsController(AppDb db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Questions.OrderBy(q => q.Subject).ToListAsync());
    public async Task<IActionResult> Quiz() => View(await db.Questions.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Check([FromBody] Dictionary<int, int> answers)
    {
        var all = await db.Questions.ToListAsync();
        return Json(new
        {
            score = all.Count(q => answers.GetValueOrDefault(q.Id) == q.Correct),
            total = all.Count,
            correct = all.ToDictionary(q => q.Id, q => q.Correct)
        });
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View("Form", new Question());

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var q = await db.Questions.FindAsync(id);
        return q == null ? NotFound() : View("Form", q);
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Save(Question q)
    {
        if (!ModelState.IsValid) return View("Form", q);
        db.Questions.Update(q); // Id = 0 adds, otherwise updates
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var q = await db.Questions.FindAsync(id);
        if (q == null) return NotFound();
        db.Remove(q);
        await db.SaveChangesAsync();
        return Ok();
    }
}
