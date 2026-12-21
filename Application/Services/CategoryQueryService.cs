using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using PersonalTaskManager.Application.Contracts;
using PersonalTaskManager.Domain;
using PersonalTaskManager.Infrastructure.Data;

namespace PersonalTaskManager.Application.Services
{
    public class CategoryQueryService : ICategoryQueryService
    {
        private readonly TaskManagerDbContext _context;
        public CategoryQueryService(TaskManagerDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() 
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }

      


    }
}
