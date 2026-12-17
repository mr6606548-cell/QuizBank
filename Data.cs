using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace QuizBank;

public class Question
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Subject { get; set; }
    [Required, StringLength(300)] public string Text { get; set; }
    [Required] public string Option1 { get; set; }
    [Required] public string Option2 { get; set; }
    [Required] public string Option3 { get; set; }
    [Required] public string Option4 { get; set; }
    [Range(1, 4), Display(Name = "Correct option")] public int Correct { get; set; } = 1;
    public string[] Options() => new[] { Option1, Option2, Option3, Option4 };
}

public class AppDb : IdentityDbContext<IdentityUser>
{
    public AppDb(DbContextOptions<AppDb> o) : base(o) { }
    public DbSet<Question> Questions { get; set; }
}

public static class Seed
{
    public static async Task Run(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDb>();
        await db.Database.EnsureCreatedAsync();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var r in new[] { "Admin", "User" })
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

        var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByEmailAsync("admin@quiz.com");
        if (admin == null)
        {
            admin = new IdentityUser { UserName = "admin@quiz.com", Email = "admin@quiz.com" };
            await users.CreateAsync(admin, "Admin@123");
        }
        if (!await users.IsInRoleAsync(admin, "Admin")) await users.AddToRoleAsync(admin, "Admin");

        if (!await db.Questions.AnyAsync())
        {
            Question Q(string s, string t, string a, string b, string c, string d, int k) =>
                new() { Subject = s, Text = t, Option1 = a, Option2 = b, Option3 = c, Option4 = d, Correct = k };
            db.Questions.AddRange(
                Q("SQL", "Which clause filters groups?", "WHERE", "HAVING", "ORDER BY", "LIMIT", 2),
                Q("SQL", "Which command removes a whole table?", "DELETE", "TRUNCATE", "DROP", "ALTER", 3),
                Q("HTML", "Which tag creates a link?", "<a>", "<link>", "<href>", "<url>", 1),
                Q("CSS", "Which property changes text color?", "font", "background", "text-style", "color", 4));
            await db.SaveChangesAsync();
        }
    }
}
