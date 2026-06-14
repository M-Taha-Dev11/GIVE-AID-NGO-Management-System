using E_project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace E_project.Controllers
{
    [Authorize(Roles = "Admin")]

    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _env = env;
            _userManager = userManager;
        }
        public async Task<IActionResult> Dashboard()
        {
            AdminDashboardVMModel dashboardData = new AdminDashboardVMModel
            {
                TotalCategories = await _context.Categories.CountAsync(),
                TotalNGOs = await _context.NGOs.CountAsync(),
                TotalDonations = await _context.Donations
                    .Where(d => d.PaymentStatus == "Sucessfull")
                    .SumAsync(d => d.Amount)
            };

            return View(dashboardData);
        }
        public async Task<IActionResult> ManageCategories()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }

        public async Task<IActionResult> UpdateCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(CategoryModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var category = await _context.Categories.FindAsync(model.CategoryId);
            if (category == null) return NotFound();

            category.CategoryName = model.CategoryName;
            category.Description = model.Description;

            await _context.SaveChangesAsync();
            return RedirectToAction("ManageCategories");
        }
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageCategories");
        }

        public IActionResult AddCategory()
        {
            return View();
        }

        // POST: Add Category
        [HttpPost]
        public async Task<IActionResult> AddCategory(CategoryModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Categories.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageCategories");
        }

        public async Task<IActionResult> ManageNGOs()
        {
            var ngos = await _context.NGOs
                .Include(n => n.Category)
                .ToListAsync();

            return View(ngos);
        }

        public async Task<IActionResult> AddNGO()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "CategoryId",
                "CategoryName"
            );

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddNGO(NGOModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    await _context.Categories.ToListAsync(),
                    "CategoryId",
                    "CategoryName"
                );
                return View(model);
            }

            // Add NGO to database
            _context.NGOs.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageNGOs");
        }

        public async Task<IActionResult> DeleteNGO(int id)
        {
            var ngo = await _context.NGOs.FindAsync(id);

            if (ngo == null)
                return NotFound();

            _context.NGOs.Remove(ngo);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageNGOs");
        }

        public async Task<IActionResult> UpdateNGO(int id)
        {
            var ngo = await _context.NGOs.FindAsync(id);
            if (ngo == null) return NotFound();

            // Populate Category dropdown
            var categories = await _context.Categories.ToListAsync();
            ViewBag.CategoryList = new SelectList(categories, "CategoryId", "CategoryName", ngo.CategoryId);

            return View(ngo);
        }

        // POST: Edit NGO
        [HttpPost]
        public async Task<IActionResult> UpdateNGO(NGOModel ngo)
        {
            if (!ModelState.IsValid)
            {
                _context.NGOs.Update(ngo);
                await _context.SaveChangesAsync();
                return RedirectToAction("ManageNGOs"); // Replace with your NGOs list page
            }

            // Repopulate Category dropdown if validation fails
            var categories = await _context.Categories.ToListAsync();
            ViewBag.CategoryList = new SelectList(categories, "CategoryId", "CategoryName", ngo.CategoryId);

            return View(ngo);
        }
        // Manage Donations page 

        public async Task<IActionResult> ManageDonations()
        {
            var donations = await _context.Donations.ToListAsync();

            return View(donations);
        }

        // Delete: Admin/DeleteDonation
        public async Task<IActionResult> DeleteDonation(int id)
        {
            var donation = await _context.Donations.FindAsync(id);

            if (donation == null)
            {
                return NotFound();
            }

            _context.Donations.Remove(donation);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageDonations");
        }

        public async Task<IActionResult> ManageQueries()
        {
            var queries = await _context.Queries.ToListAsync();


            return View(queries);
        }

        // Delete: Admin/DeleteQuery
        public async Task<IActionResult> DeleteQuery(int id)
        {
            var query = await _context.Queries.FindAsync(id);

            if (query == null)
                return NotFound();

            _context.Queries.Remove(query);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageQueries");
        }

        public async Task<IActionResult> ManagePartners()
        {
            var partners = await _context.Partners.ToListAsync();
            return View(partners);
        }

        public async Task<IActionResult> AddPartner()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPartner(PartnersModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Partners.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManagePartners");
        }
        public async Task<IActionResult> UpdatePartner(int id)
        {
            var partner = await _context.Partners.FindAsync(id);

            if (partner == null)
            {
                return NotFound();
            }

            return View(partner);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePartner(PartnersModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Partners.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManagePartners");
        }
        public async Task<IActionResult> DeletePartner(int id)
        {
            var partner = await _context.Partners.FindAsync(id);

            if (partner == null)
            {
                return NotFound();
            }

            _context.Partners.Remove(partner);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManagePartners");
        }

        public async Task<IActionResult> ManagePrograms()
        {
            var programs = await _context.Programs.ToListAsync();
            return View(programs);
        }

        public async Task<IActionResult> AddProgram()
        {
            var ngos = await _context.NGOs.ToListAsync();

            // Pass NGOs to ViewBag for the dropdown
            ViewBag.NGOList = new SelectList(ngos, "NGOId", "NGOName");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddProgram(ProgramsModel program)
        {
            if (ModelState.IsValid)
            {
                _context.Programs.Add(program);
                await _context.SaveChangesAsync();
                return RedirectToAction("ManagePrograms");
            }

            // If model state is invalid, repopulate the dropdown
            var ngos = await _context.NGOs.ToListAsync();
            ViewBag.NGOList = new SelectList(ngos, "NGOId", "NGOName", program.NGOId);

            return View(program);
        }

        // EDIT (GET)
        public async Task<IActionResult> UpdateProgram(int id)
        {
            var program = await _context.Programs.FindAsync(id);
            if (program == null) return NotFound();

            ViewBag.NGOList = new SelectList(await _context.NGOs.ToListAsync(), "NGOId", "NGOName", program.NGOId);
            return View(program);
        }

        // EDIT (POST)
        [HttpPost]
        public async Task<IActionResult> UpdateProgram(ProgramsModel program)
        {
            if (ModelState.IsValid)
            {
                _context.Programs.Update(program);
                await _context.SaveChangesAsync();
                return RedirectToAction("ManagePrograms");
            }
            ViewBag.NGOList = new SelectList(await _context.NGOs.ToListAsync(), "NGOId", "NGOName", program.NGOId);
            return View(program);
        }


        // DELETE (GET)
        public async Task<IActionResult> DeleteProgram(int id)
        {
            var program = await _context.Programs.FindAsync(id);
            if (program == null)
            {
                return NotFound();
            }

            _context.Programs.Remove(program);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManagePrograms");
        }

        public async Task<IActionResult> ManageGallery()
        {
            var gallery = await _context.Gallery.ToListAsync();
            return View(gallery);
        }
        public async Task<IActionResult> AddGallery()
        {
            ViewBag.NGOs = await _context.NGOs.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddGallery(GalleryModel gallery, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // ✅ Correct folder path
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Gallery");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                // ✅ Save relative path for DB
                gallery.ImagePath = "Gallery/" + fileName;
            }

            _context.Gallery.Add(gallery);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageGallery");
        }

        public async Task<IActionResult> UpdateGallery(int id)
        {
            var gallery = await _context.Gallery.FindAsync(id);
            if (gallery == null)
            {
                return NotFound();
            }

            ViewBag.NGOs = await _context.NGOs.ToListAsync();

            return View(gallery);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGallery(GalleryModel model, IFormFile ImageFile)
        {
            var gallery = await _context.Gallery.FindAsync(model.ImageId);
            if (gallery == null)
            {
                return NotFound();
            }

            // Update simple fields
            gallery.Caption = model.Caption;
            gallery.NGOId = model.NGOId;

            // If new image uploaded
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Gallery");
                Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                // OPTIONAL: delete old image file
                if (!string.IsNullOrEmpty(gallery.ImagePath))
                {
                    string oldPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        gallery.ImagePath
                    );

                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                gallery.ImagePath = "Gallery/" + fileName;
            }

            _context.Gallery.Update(gallery);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageGallery");
        }

        public async Task<IActionResult> DeleteGallery(int id)
        {
            var gallery = await _context.Gallery.FindAsync(id);

            if (gallery == null)
            {
                return NotFound();
            }

            // Delete image file from wwwroot
            if (!string.IsNullOrEmpty(gallery.ImagePath))
            {
                var imagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    gallery.ImagePath.Replace("/", "\\")
                );

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Gallery.Remove(gallery);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageGallery");
        }

        public async Task<IActionResult> ManageAspNetUsers()
        {
            var users = await _userManager.Users.ToListAsync();

            return View(users);
        }

        public async Task<IActionResult> UpdateAspNetUsers(string id)
        {
            if (id == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAspNetUsers(string id, string UserName, string Email)
        {
            if (id == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            user.UserName = UserName;
            user.Email = Email;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return RedirectToAction("ManageAspNetUsers");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(user);
        }

        public async Task<IActionResult> DeleteAspNetUsers(string id)
        {
            if (id == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            await _userManager.DeleteAsync(user);

            return RedirectToAction("ManageAspNetUsers");
        }

    }
}

