using E_project.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;


namespace E_project.Controllers
{
    public class DonateController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DonateController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Donate()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        public IActionResult GetNGOs(int categoryId)
        {
            var ngos = _context.NGOs
       .Where(n => n.CategoryId == categoryId)
       .Select(n => new
       {
           NGOId = n.NGOId,
           NGOName = n.NGOName
       })
       .ToList();

            return Json(ngos);
        }
        [HttpPost]
        public async Task<IActionResult> Donate(DonationModel donation)
        {
            var user = await _userManager.GetUserAsync(User);
           
            donation.UserId = user.Id;
            donation.DonationDate = DateTime.Now;
            donation.PaymentMethod = "Card";
            donation.PaymentStatus = "Sucessfull";

            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            ViewBag.SuccessMessage = "Donation Done ❤️ Thank you for your support!";

            // Reload categories again (IMPORTANT)
            ViewBag.Categories = _context.Categories.ToList();

            return View();
        }

        public IActionResult DonateSuccess()
        {
           
            return View();
        }
    }

}
