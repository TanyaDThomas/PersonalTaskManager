namespace PersonalTaskManager.Application.DTOs
{
    public class ItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string Price { get; set; } = "";
    }
}
