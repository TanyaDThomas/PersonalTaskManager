using Microsoft.AspNetCore.Mvc;
using PersonalTaskManager.Domain;

namespace PersonalTaskManager.Application.Contracts
{
    public interface ICategoryQueryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
    
  
    }
}
