using PersonalTaskManager.Domain;

namespace PersonalTaskManager.ViewModels
{
    public class ToDoDetailsViewModel
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = "";
        public string? Description { get; set; } 
        public DateTime? DueDate { get; set; }
        public Category Category { get; set; } = null!;
        public bool IsCompleted { get; set; } = false;

        public string UserId { get; set; } = "";
    }
}
