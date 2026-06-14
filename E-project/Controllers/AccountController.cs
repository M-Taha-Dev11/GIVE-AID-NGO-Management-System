using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Identity.Client;
using System.Threading.Tasks;

namespace E_project.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task <IActionResult> Register(string email , string password, string role,string PhoneNumber)
        {
            var user = new IdentityUser
            {
                Email = email,
                UserName = email,
                PhoneNumber = PhoneNumber
            };

            var result= await _userManager.CreateAsync(user,password);
            if (!result.Succeeded)
            {
                ViewBag.Error=string.Join("<br>", result.Errors.Select(e => e.Description));
                return View();
            }
            await _userManager.AddToRoleAsync(user, role);
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Login(string email, string password)
        {
            var result=await _signInManager.PasswordSignInAsync(email, password,false,false);
            if (!result.Succeeded)
            {
                ViewBag.Error = "Invalid Login Details";
                return View();
            }
            var user = await _userManager.FindByEmailAsync(email);
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
            {
                return RedirectToAction("Dashboard","Admin");
            }
            return RedirectToAction("Dashboard", "User");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

    }
}
