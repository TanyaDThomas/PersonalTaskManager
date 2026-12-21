using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PersonalTaskManager.Domain
{
    public class ToDo
    {
        public int Id { get; set; }

        
        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public bool IsCompleted { get; set; } = false;

        public string UserId { get; set; } = "";

        
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        public string? DeletedByUserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string TaskName { get; set; } = "";
    }
}
