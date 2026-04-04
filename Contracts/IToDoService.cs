using Microsoft.AspNetCore.Mvc;
using PersonalTaskManager.Models;

namespace PersonalTaskManager.Contracts
{
    public interface IToDoService
    {
        Task<ToDo> CreateAsync(ToDo todo);
        Task<bool> UpdateAsync(ToDo todo);
        Task<bool> DeleteAsync(int id);
       
    }
}
