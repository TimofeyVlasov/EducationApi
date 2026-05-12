namespace WebAPI.Models.DTO
{
    public class StudentProgressRequestDto
    {
        public int StudentId { get; set; }
        public int CompletedModules { get; set; } = 0;
        public string? Description { get; set; } = null;
    }
}
