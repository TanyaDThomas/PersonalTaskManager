using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Application.Contracts;
using PersonalTaskManager.Domain;
using PersonalTaskManager.Infrastructure.Data;

namespace PersonalTaskManager.Application.Services
{
    public class ToDoService : IToDoService
    {
        public readonly TaskManagerDbContext _context;

        public ToDoService(TaskManagerDbContext context)
        {
            _context = context;
        }


        public async Task<ToDo> CreateAsync(ToDo todo)
        {
           _context.ToDos.Add(todo);
           await _context.SaveChangesAsync();
            return todo;
        }

 

    public async Task<bool> DeleteAsync(int id)
        {
            var todo = _context.ToDos
                .FirstOrDefault(t => t.Id == id);

            if (todo == null) return false;

            _context.ToDos.Remove(todo);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> UpdateAsync(ToDo todo)
        {
           
                _context.ToDos.Update(todo);
                await _context.SaveChangesAsync();
                return true;
        }




    }
}
