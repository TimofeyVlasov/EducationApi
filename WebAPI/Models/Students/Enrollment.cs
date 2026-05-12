using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Students
{
    public class Enrollment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string ModuleName { get; set; }        // название модуля / дисциплины
        public string Description { get; set; }      // описание модуля
        public string Status { get; set; }            // в процессе / завершено / отчислен
        public string Grade { get; set; }             // оценка

        // public Student Student { get; set; }
    }
}