using PersonalTaskManager.Domain;

namespace PersonalTaskManager.Application.Contracts
{
    public interface ICategoryService
    {
        Task<Category> CreateAsync(Category category);
        Task<bool> DeleteAsync(int id);
    }
}
