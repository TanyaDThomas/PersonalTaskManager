using Microsoft.AspNetCore.Mvc;
using PersonalTaskManager.Models;

namespace PersonalTaskManager.Contracts
{
    public interface ICategoryQueryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
    
        //Task<IEnumerable<Category>> GetByCategoryAsync();
    }
}
