using Microsoft.AspNetCore.Authorization;
//using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Contracts;
using PersonalTaskManager.Data;
using PersonalTaskManager.Models;
using PersonalTaskManager.Services;
using PersonalTaskManager.ViewModels;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PersonalTaskManager.Controllers
{
    [Authorize]
    public class ToDoController : Controller
    {

        private readonly IToDoService _todoService;
        private readonly IToDoQueryService _queryService;
        private readonly TaskManagerDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ToDoController(TaskManagerDbContext context, IToDoQueryService queryService, IToDoService todoService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _queryService = queryService;
            _todoService = todoService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos
                .Include(t => t.Category)
                .Where(t => !t.IsDeleted);

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            if (categoryId != null)
            {
                query = query.Where(t => t.CategoryId == categoryId);
            }

            var todos = await query.ToListAsync();

            var viewModel = new ToDoIndexViewModel
            {
                Tasks = todos
            };

            return View(viewModel);
        }

        //public async Task<IActionResult> Index()
        //{
        //    var userId = _userManager.GetUserId(User);
        //    var isAdmin = User.IsInRole("Admin");  

        //    List<ToDo> todos;

        //    if (isAdmin)
        //    {
        //        todos = await _context.ToDos
        //            .Include(t => t.Category)
        //            .Where(t => !t.IsDeleted)
        //            .ToListAsync();
        //    }
        //    else
        //    {
        //        todos = await _context.ToDos
        //            .Include(t => t.Category)
        //            .Where(t => t.UserId == userId && !t.IsDeleted)
        //            .ToListAsync();
        //    }

        //    var viewModel = new ToDoIndexViewModel
        //    {
        //        Tasks = todos
        //    };

        //    return View(viewModel);
        //}

        //GET Details ToDO
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos.AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            var todo = await _context.ToDos
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id);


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

        //GET Create ToDo
        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);

            var viewModel = new ToDoCreateViewModel
            {
                Categories = _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(ToDoCreateViewModel viewModel)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            if (!ModelState.IsValid)
            {
                viewModel.Categories = await _context.Categories
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

                return View(viewModel);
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



        //GET Edit ToDo 5
        public async Task<IActionResult> Update(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos.AsQueryable();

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
                Categories = _context.Categories.ToList(),
                UserId = userId
            };

            return View(viewModel);
        }

        //POST Edit ToDo 5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ToDoUpdateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Categories = _context.Categories.ToList();
                return View(viewModel);
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos.AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            var todo = await _context.ToDos
                .FirstOrDefaultAsync(t => t.Id == viewModel.Id && t.UserId == userId);

            if (todo == null) return NotFound();

            todo.TaskName = viewModel.TaskName;
            todo.Description = viewModel.Description;
            todo.DueDate = viewModel.DueDate;
            todo.CategoryId = viewModel.CategoryId;
            todo.IsCompleted = viewModel.IsCompleted;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //POST Delete ToDo 5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.ToDos.AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(t => t.UserId == userId);
            }

            var todo = await query.FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null) return NotFound();
            todo.DeletedAt = DateTime.UtcNow;
            todo.IsDeleted = true;
            
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}
