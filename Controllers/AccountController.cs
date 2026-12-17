using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace QuizBank.Controllers;

public class Credentials
{
    [Required, EmailAddress] public string Email { get; set; }
    [Required, DataType(DataType.Password)] public string Password { get; set; }
}

public class AccountController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : Controller
{
    public IActionResult Login() => View();
    public IActionResult Register() => View();
    public IActionResult AccessDenied() => View();

    [HttpPost]
    public async Task<IActionResult> Login(Credentials m)
    {
        if (ModelState.IsValid)
        {
            var r = await signIn.PasswordSignInAsync(m.Email, m.Password, false, false);
            if (r.Succeeded) return RedirectToAction("Index", "Home");
            ModelState.AddModelError("", "Wrong email or password.");
        }
        return View(m);
    }

    [HttpPost]
    public async Task<IActionResult> Register(Credentials m)
    {
        if (!ModelState.IsValid) return View(m);
        var user = new IdentityUser { UserName = m.Email, Email = m.Email };
        var r = await users.CreateAsync(user, m.Password);
        if (!r.Succeeded)
        {
            foreach (var e in r.Errors) ModelState.AddModelError("", e.Description);
            return View(m);
        }
        await users.AddToRoleAsync(user, "User");
        await signIn.SignInAsync(user, false);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Login");
    }
}
