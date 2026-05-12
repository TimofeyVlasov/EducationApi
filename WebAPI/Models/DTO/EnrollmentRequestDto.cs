namespace WebAPI.Models.DTO
{
    public class EnrollmentRequestDto
    {
        public int StudentId { get; set; }
        public string ModuleName { get; set; }
        public string? Description { get; set; } = null;
        public string Status { get; set; }
        public string Grade { get; set; }
    }
}