using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using PersonalTaskManager.Contracts;
using PersonalTaskManager.Data;
using PersonalTaskManager.Models;

namespace PersonalTaskManager.Services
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

        //public async Task<IEnumerable<Category>> GetByCategoryAsync()
        //{
        //    return await _context.Categories
        //        .AsNoTracking()
        //        .GroupBy(c => c.Id)
        //}


    }
}
