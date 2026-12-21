
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Infrastructure.Data;
using PersonalTaskManager.ViewModels;

namespace PersonalTaskManager.Controllers
{
    public class RecycleBinController : Controller
    {
        private readonly TaskManagerDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public RecycleBinController(
            TaskManagerDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var binItems = await _context.ToDos
                .Where(r => r.DeletedByUserId == userId && r.IsDeleted)
                .Select(r => new RecycleBinViewModel
                {
                    Id = r.Id,
                    TaskName = r.TaskName,
                    Description = r.Description,
                    DeletedAt = r.DeletedAt,
                    Category = r.Category
                })
                .ToListAsync();

            return View(binItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var binItem = await _context.ToDos
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.DeletedByUserId == userId &&
                    r.IsDeleted);

            if (binItem == null) return NotFound();

            binItem.IsDeleted = false;
            binItem.DeletedAt = null;
            binItem.DeletedByUserId = null;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var binItem = await _context.ToDos
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.DeletedByUserId == userId &&
                    r.IsDeleted);

            if (binItem == null) return NotFound();

            _context.ToDos.Remove(binItem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}





//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using PersonalTaskManager.Infrastructure.Data;
//using PersonalTaskManager.Domain;
//using PersonalTaskManager.ViewModels;
//using PersonalTaskManager.Application.Services;

//namespace PersonalTaskManager.Controllers
//{
//    public class RecycleBinController : Controller
//    {
//        public readonly TaskManagerDbContext _context;
//        public readonly UserManager<IdentityUser> _userManager;
//        public RecycleBinController(TaskManagerDbContext context, UserManager<IdentityUser> userManager)
//        {
//            _context = context;
//            _userManager = userManager;
//        }
//        public async Task<IActionResult> Index()
//        {
//            var userId = _userManager.GetUserId(User);
//            if (userId == null) return Unauthorized();

//            var binItems = await _context.ToDos
//                .Where(r => r.UserId == userId && r.IsDeleted)
//                .Select(r => new RecycleBinViewModel
//                {
//                    Id = r.Id,
//                    TaskName = r.TaskName,
//                    Description = r.Description,
//                    DeletedAt = r.DeletedAt,
//                    Category = r.Category,


//                }).ToListAsync();

//            return View(binItems);
//        }

//        //POST Restore Task 4
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Restore(int id)
//        {
//            var userId = _userManager.GetUserId(User);
//            if(userId == null) return Unauthorized();

//            var binItem = _context.ToDos
//                    .FirstOrDefault(r => r.Id == id && r.IsDeleted);

//            if (binItem == null) return NotFound();
//            binItem.IsDeleted = false;
//            await _context.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }


//        // POST delete task 4
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var userId = _userManager.GetUserId(User);
//            if (userId == null) return Unauthorized();

//            var binItem = await _context.ToDos
//                .FirstOrDefaultAsync(r => r.Id == id
//                                      && r.UserId == userId
//                                      && r.IsDeleted);

//            if (binItem == null) return NotFound();

//            _context.ToDos.Remove(binItem);
//            await _context.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }

//    }
//}
