using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Contracts;
using PersonalTaskManager.Data;
using PersonalTaskManager.Models;

namespace PersonalTaskManager.Services
{
    public class ToDoQueryService : IToDoQueryService
    {

        private readonly TaskManagerDbContext _context;
        public ToDoQueryService(TaskManagerDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ToDo>> GetAllAsync()
        {
            return await _context.ToDos
                 .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ToDo?> GetByIdAsync(int id)
        {
            return await _context.ToDos.FirstOrDefaultAsync(t => t.Id == id);
            
        }
    }
}
