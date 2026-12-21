using System.ComponentModel.DataAnnotations;

namespace PersonalTaskManager.Domain
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = "";

        public string UserId { get; set; } = "";

        public bool IsDefault { get; set; } = false;

        public List<ToDo> ToDos { get; set; } = new();

     
    }
}
