using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using PersonalTaskManager.Domain;

namespace PersonalTaskManager.ViewModels
{
    public class RecycleBinViewModel
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = "";
        public string? Description { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Category Category { get; set; } = null!;
        public int DaysSinceDeleted => DeletedAt.HasValue ? (DateTime.Now - DeletedAt.Value).Days : 0;

    }
}
