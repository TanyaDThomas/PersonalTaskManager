using PersonalTaskManager.Models;

namespace PersonalTaskManager.Contracts
{
    public interface IToDoQueryService
    {
        Task<IEnumerable<ToDo>> GetAllAsync();
        Task<ToDo?> GetByIdAsync(int id);
    }
}
