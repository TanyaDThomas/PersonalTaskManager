using PersonalTaskManager.Domain;

namespace PersonalTaskManager.ViewModels
{
    public class ToDoIndexViewModel
    {
        public List<ToDo> Tasks { get; set; } = new List<ToDo>();

        public Dictionary<string, string> OwnerEmails { get; set; } = new();
    }
}
