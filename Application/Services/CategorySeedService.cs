
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Domain;
using PersonalTaskManager.Infrastructure.Data;

namespace PersonalTaskManager.Application.Services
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
            // Don't seed categories if this user already has categories.
            var alreadySeeded = await _context.Categories
                .AnyAsync(c => c.UserId == userId);

            if (alreadySeeded)
            {
                return;
            }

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





//using Microsoft.EntityFrameworkCore;
//using PersonalTaskManager.Infrastructure.Data;
//using PersonalTaskManager.Domain;

//namespace PersonalTaskManager.Application.Services
//{
//    public class CategorySeedService
//    {
//        private readonly TaskManagerDbContext _context;

//        public CategorySeedService(TaskManagerDbContext context)
//        {
//            _context = context;
//        }

//        public async Task SeedUserCategoriesAsync(string userId)
//        {
//            var defaults = await _context.Categories
//                .Where(c => c.IsDefault)
//                .ToListAsync();

//            foreach (var category in defaults)
//            {
//                _context.Categories.Add(new Category
//                {
//                    Name = category.Name,
//                    UserId = userId,
//                    IsDefault = false
//                });
//            }

//            await _context.SaveChangesAsync();
//        }
//    }
//}
