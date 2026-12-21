
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Domain;
using PersonalTaskManager.Infrastructure.Data;
using PersonalTaskManager.ViewModels;

namespace PersonalTaskManager.Controllers
{
    [Authorize]
    public class ToDoController : Controller
    {
        private readonly TaskManagerDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ToDoController(
            TaskManagerDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: ToDo
        public async Task<IActionResult> Index(int? categoryId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos
                .Include(t => t.Category)
                .Where(t => !t.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            var todos = await query.ToListAsync();

            var viewModel = new ToDoIndexViewModel
            {
                Tasks = todos
            };

            // Retrieve owner emails for the Admin view only.
            if (isAdmin)
            {
                var ownerIds = todos
                    .Select(t => t.UserId)
                    .Distinct()
                    .ToList();

                var owners = await _userManager.Users
                    .Where(u => ownerIds.Contains(u.Id))
                    .ToListAsync();

                viewModel.OwnerEmails = owners.ToDictionary(
                    u => u.Id,
                    u => u.Email ?? u.UserName ?? "Unknown");
            }

            return View(viewModel);
        }

        // GET: ToDo/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos
                .Include(t => t.Category)
                .Where(t => !t.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            var todo = await query.FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null) return NotFound();

            var viewModel = new ToDoDetailsViewModel
            {
                Id = todo.Id,
                TaskName = todo.TaskName,
                Description = todo.Description,
                DueDate = todo.DueDate,
                Category = todo.Category,
                IsCompleted = todo.IsCompleted,
                UserId = todo.UserId
            };

            return View(viewModel);
        }

        // GET: ToDo/Create
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var viewModel = new ToDoCreateViewModel
            {
                Categories = await _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // POST: ToDo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(ToDoCreateViewModel viewModel)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == viewModel.CategoryId && c.UserId == userId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    nameof(viewModel.CategoryId),
                    "Please select a valid category.");
            }

            if (!ModelState.IsValid)
            {
                viewModel.Categories = await _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

                return View("Create", viewModel);
            }

            var todo = new ToDo
            {
                TaskName = viewModel.TaskName,
                Description = viewModel.Description,
                DueDate = viewModel.DueDate,
                CategoryId = viewModel.CategoryId,
                IsCompleted = false,
                UserId = userId
            };

            _context.ToDos.Add(todo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: ToDo/Update/5
        public async Task<IActionResult> Update(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos
                .Where(t => !t.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            var todo = await query.FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null) return NotFound();

            var viewModel = new ToDoUpdateViewModel
            {
                Id = todo.Id,
                TaskName = todo.TaskName,
                Description = todo.Description,
                DueDate = todo.DueDate,
                CategoryId = todo.CategoryId,
                Categories = await _context.Categories
                    .Where(c => c.UserId == todo.UserId)
                    .ToListAsync(),
                UserId = todo.UserId,
                IsCompleted = todo.IsCompleted
            };

            return View(viewModel);
        }

        // POST: ToDo/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ToDoUpdateViewModel viewModel)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos
                .Where(t => !t.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            var todo = await query.FirstOrDefaultAsync(t => t.Id == viewModel.Id);

            if (todo == null) return NotFound();

            var categoryExists = await _context.Categories
                .AnyAsync(c =>
                    c.Id == viewModel.CategoryId &&
                    c.UserId == todo.UserId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    nameof(viewModel.CategoryId),
                    "Please select a valid category.");
            }

            if (!ModelState.IsValid)
            {
                viewModel.Categories = await _context.Categories
                    .Where(c => c.UserId == todo.UserId)
                    .ToListAsync();

                return View(viewModel);
            }

            todo.TaskName = viewModel.TaskName;
            todo.Description = viewModel.Description;
            todo.DueDate = viewModel.DueDate;
            todo.CategoryId = viewModel.CategoryId;
            todo.IsCompleted = viewModel.IsCompleted;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: ToDo/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos
                .Where(t => !t.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            var todo = await query.FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null) return NotFound();

            todo.DeletedAt = DateTime.UtcNow;
            todo.DeletedByUserId = userId;
            todo.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}






