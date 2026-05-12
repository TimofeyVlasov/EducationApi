using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebAPI.Models.Students;

namespace WebAPI.Models.Students
{
    public class StudentProgress
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int CompletedModules { get; set; } = 0;   // количество пройденных модулей
        public string? Description { get; set; } = null; // описание достижений
        // public Student Student { get; set; }
    }
}