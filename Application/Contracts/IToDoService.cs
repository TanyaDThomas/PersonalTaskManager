using Microsoft.AspNetCore.Mvc;
using PersonalTaskManager.Domain;

namespace PersonalTaskManager.Application.Contracts
{
    public interface IToDoService
    {
        Task<ToDo> CreateAsync(ToDo todo);
        Task<bool> UpdateAsync(ToDo todo);
        Task<bool> DeleteAsync(int id);
       
    }
}
