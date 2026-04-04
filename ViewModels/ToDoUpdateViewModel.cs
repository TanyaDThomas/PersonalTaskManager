using PersonalTaskManager.Models;

namespace PersonalTaskManager.ViewModels
{
    public class ToDoUpdateViewModel
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = "";
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }

        public int CategoryId { get; set; }
        public List<Category> Categories { get; set; } = new List<Category>();

        public bool IsCompleted { get; set; }

        public string UserId { get; set; } = "";

    }
}
