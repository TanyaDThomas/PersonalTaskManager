using Microsoft.AspNetCore.Mvc;
using PersonalTaskManager.Application.Contracts;
using PersonalTaskManager.Domain;
using PersonalTaskManager.Infrastructure.Data;

namespace PersonalTaskManager.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly TaskManagerDbContext _context;

        public CategoryService(TaskManagerDbContext context)
        {
            _context = context;
        }
        public async Task<Category> CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        //POST Delete Category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<bool> DeleteAsync(int id)
        {
            var catId = _context.Categories
               .FirstOrDefault(a => a.Id == id);

            if (catId == null) return false;

            _context.Categories.Remove(catId);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
