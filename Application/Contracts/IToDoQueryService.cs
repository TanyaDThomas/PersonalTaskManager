using PersonalTaskManager.Domain;

namespace PersonalTaskManager.Application.Contracts
{
    public interface IToDoQueryService
    {
        Task<IEnumerable<ToDo>> GetAllAsync();
        Task<ToDo?> GetByIdAsync(int id);
    }
}
