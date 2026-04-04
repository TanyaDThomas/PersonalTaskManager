using PersonalTaskManager.Models;

namespace PersonalTaskManager.ViewModels
{
    public class ToDoCreateViewModel
    {
        public string TaskName { get; set; } = "";
        public string? Description { get; set; } 
        public DateTime? DueDate { get; set; }

        public int CategoryId { get; set; }
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}
