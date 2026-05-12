using WebAPI.Models.Users;

namespace WebAPI.Models.Students
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } // имя
        public string LastName { get; set; } // фамилия
        public string MiddleName { get; set; } // отчество
        public string Email { get; set; } // эл. почта
        public string PhoneNumber { get; set; } // номер телефона
        public DateTime BirthDate { get; set; } // дата рождения

        public List<Enrollment> Enrollment { get; set; }
        public List<StudentProgress> StudentProgress { get; set; }
        public List<UserFile> UserFiles { get; set; }
    }
}