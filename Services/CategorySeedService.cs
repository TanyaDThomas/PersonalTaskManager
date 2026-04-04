using PersonalTaskManager.Data;
using PersonalTaskManager.Models;
using Microsoft.EntityFrameworkCore;

namespace PersonalTaskManager.Services
{
    public class CategorySeedService
    {
        private readonly TaskManagerDbContext _context;

        public CategorySeedService(TaskManagerDbContext context)
        {
            _context = context;
        }

        public async Task SeedUserCategoriesAsync(string userId)
        {
            var defaults = await _context.Categories
                .Where(c => c.IsDefault)
                .ToListAsync();

            foreach (var category in defaults)
            {
                _context.Categories.Add(new Category
                {
                    Name = category.Name,
                    UserId = userId,
                    IsDefault = false
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}
