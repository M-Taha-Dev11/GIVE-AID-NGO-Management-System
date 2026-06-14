using E_project.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers
{
    public class HelpCenterController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HelpCenterController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult HelpCenter()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> HelpCenter(QueriesModel Queries)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login","Account");
            }

            Queries.UserId = user.Id;

            _context.Queries.Add(Queries);
            await _context.SaveChangesAsync();

            return RedirectToAction("ContactFormSuccess"); // or Success page
        }
        
        public IActionResult ContactFormSuccess()
        {
            return View();
        }
    }
}
