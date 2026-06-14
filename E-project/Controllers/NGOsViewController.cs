using E_project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace E_project.Controllers
{
    public class NGOsViewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NGOsViewController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var ngos = _context.NGOs
                .Include(n => n.Category) // Join with Categories table
                .Select(n => new NGOsNormal_Details_Model
                {
                    NGOId = n.NGOId,
                    NGOName = n.NGOName,
                    CategoryName = n.Category.CategoryName, // now works
                    Description = n.Description,
                    Address = n.Address,
                    ContactEmail = n.ContactEmail,
                    ContactPhone = n.ContactPhone
                })
                 .ToList();

            ViewBag.TotalNGOs = ngos.Count;

            return View(ngos); // now works
        }
        public IActionResult Details(int id)
        {
            var ngo = _context.NGOs
                .Include(n => n.Category)
                .Where(n => n.NGOId == id)
                .Select(n => new NGODetailsViewModel
                {
                    NGOId = n.NGOId,
                    NGOName = n.NGOName,
                    CategoryName = n.Category.CategoryName,
                    Description = n.Description,
                    Address = n.Address,
                    ContactEmail = n.ContactEmail,
                    ContactPhone = n.ContactPhone,
                    GalleryImages = _context.Gallery
                        .Where(g => g.NGOId == n.NGOId)
                        .Select(g => new GalleryImage
                        {
                            ImagePath = g.ImagePath,
                            Caption = g.Caption
                        })
                        .ToList()
                })
                .FirstOrDefault();

            if (ngo == null)
                return NotFound();

            return View(ngo);
        }
    }


}
