using PersonalTaskManager.Models;

namespace PersonalTaskManager.Contracts
{
    public interface ICategoryService
    {
        Task<Category> CreateAsync(Category category);
        Task<bool> DeleteAsync(int id);
    }
}
