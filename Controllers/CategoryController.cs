using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Application.Contracts;
using Microsoft.AspNetCore.Identity;
using SQLitePCL;
using PersonalTaskManager.Domain;
using PersonalTaskManager.Infrastructure.Data;

namespace PersonalTaskManager.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly TaskManagerDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CategoryController( TaskManagerDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int id)
        {
            var userId = _userManager.GetUserId(User);

            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return View(categories);
        }

        //GET Create Category
        public async Task<IActionResult> Create()
        {
            return View();
        }

        //POST Create Category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            if (ModelState.IsValid)
            {
                category.UserId = userId;  
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        //POST Delete Category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
