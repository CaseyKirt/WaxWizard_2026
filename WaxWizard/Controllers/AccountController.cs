using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WaxWizard.Helpers;
using WaxWizard.ViewModels;

namespace WaxWizard.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public string Index()
        {
            return "Account";
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, lockoutOnFailure: false);
                if(result.Succeeded)
                {
                    return RedirectToAction("Index", "SkiAreas");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt");
                }
            }

            TempData["LoginModel"] = JsonSerializer.Serialize(model, JsonDefaults.Options);
            TempData["LoginErrors"] = JsonSerializer.Serialize(ModelState.Values.SelectMany(s => s.Errors).Select(e => e.ErrorMessage).ToList(), JsonDefaults.Options);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        //public async Task<IActionResult> CreateUser()
        //{
        //    var user = new IdentityUser
        //    {
        //        //UserName = "t.dev.0923@gmail.com",
        //        //Email = "t.dev.0923@gmail.com",
        //        //EmailConfirmed = true,
        //    };

        //    //var result = await _userManager.CreateAsync(user, "Password!@#123");
        //    if (result.Succeeded)
        //    {
        //        return Ok("User created successfully");
        //    }
        //    else
        //    {
        //        foreach (var error in result.Errors)
        //        {
        //            ModelState.AddModelError(string.Empty, error.Description);
        //        }
        //    }
        //    return BadRequest(ModelState);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
