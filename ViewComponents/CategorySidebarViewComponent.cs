using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Infrastructure.Data;

namespace PersonalTaskManager.ViewComponents
{

public class CategorySidebarViewComponent : ViewComponent
    {
        private readonly TaskManagerDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CategorySidebarViewComponent(
            TaskManagerDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(UserClaimsPrincipal);

            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return View(categories);
        }
    }
}

