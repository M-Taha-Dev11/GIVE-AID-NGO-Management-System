using E_project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_project.Controllers
{
    public class PartnersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PartnersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OurPartners()
        {
            var partners = await _context.Partners.ToListAsync();
            return View(partners);
        }
    }
}
