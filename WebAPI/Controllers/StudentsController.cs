using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebAPI.DbContexts;
using WebAPI.Models.DTO;
using WebAPI.Models.Students;


namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private ApplicationContext _context;

        public StudentsController()
        {
            _context = new ApplicationContext();
        }

        [HttpGet("students")]
        public IEnumerable<Student> GetStudents()
        {
            return _context.Students.Include(s => s.StudentProgress).Include(s => s.Enrollment).Include(s => s.UserFiles).ToList();
        }

        [HttpPost("students")]
        [Authorize(Roles = "admin, manager")]

        public IActionResult CreateStudent([FromBody] StudentRequestDto studentDto)
        {
            var course = _context.Courses.Include(s => s.Students)
            .FirstOrDefault(c => c.Id == studentDto.CourseId);
            if (course != null)
            {
                var _student = _context.Students.Add(new Student
                {
                    BirthDate = studentDto.BirthDate,
                    Email = studentDto.Email,
                    FirstName = studentDto.FirstName,
                    LastName = studentDto.LastName,
                    MiddleName = studentDto.MiddleName,
                    PhoneNumber = studentDto.PhoneNumber,
                });
                _context.SaveChanges();
                if (course.Students == null)
                {
                    course.Students = new List<Student>();
                }
                course.Students.Add(_student.Entity);
                _context.SaveChanges();
                return Ok(_student.Entity.Id);
            }
            return BadRequest("Course not found");
        }

        [HttpPut("students")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult UpdateStudent([FromBody] Student student)
        {
            var _student = _context.Students.FirstOrDefault(s => s.Id == student.Id);
            if (_student != null)
            {
                _student.BirthDate = student.BirthDate;
                _student.Email = student.Email;
                _student.FirstName = student.FirstName;
                _student.LastName = student.LastName;
                _student.MiddleName = student.MiddleName;
                _student.PhoneNumber = student.PhoneNumber;
                _context.SaveChanges();
                return Ok();
            }
            return BadRequest("Student not found");
        }

        [HttpDelete("student")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult DeleteStudent(int id)
        {
            var _student = _context.Students
                .Include(s => s.UserFiles)
                .Include(s => s.Enrollment)
                .Include(s => s.StudentProgress)
                .FirstOrDefault(s => s.Id == id);
            if (_student != null)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "filesStorage");
                foreach (var file in _student.UserFiles)
                {
                    System.IO.File.Delete(Path.Combine(path, file.SystemName));
                }

                _context.UserFiles.RemoveRange(_student.UserFiles);
                _context.Enrollments.RemoveRange(_student.Enrollment);
                _context.StudentProgresses.RemoveRange(_student.StudentProgress);
                _context.Students.Remove(_student);
                _context.SaveChanges();
                return Ok();
            }
            return BadRequest("Student not found");
        }

        [HttpPost("studentprogress")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult AddStudentProgress([FromBody] StudentProgressRequestDto studentProgress)
        {
            var _student = _context.Students.FirstOrDefault(s => s.Id == studentProgress.StudentId);
            if (_student != null)
            {
                if (_student.StudentProgress == null)
                {
                    _student.StudentProgress = new List<StudentProgress>();
                }
                _student.StudentProgress.Add(new StudentProgress
                {
                    Description = studentProgress.Description,
                    CompletedModules = studentProgress.CompletedModules
                });
                _context.SaveChanges();
                var weId = _student.StudentProgress.LastOrDefault()?.Id ?? 0;
                return Ok(weId);
            }
            return BadRequest("Student not found");
        }

        [HttpDelete("studentprogress")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult DeleteStudentProgress(int id)
        {
            var _studentProgress = _context.StudentProgresses.FirstOrDefault(sp => sp.Id == id);
            if (_studentProgress != null)
            {
                _context.StudentProgresses.Remove(_studentProgress);
                _context.SaveChanges();
                return Ok();
            }
            return BadRequest("Student progress entry not found");
        }

        [HttpPost("enrollment")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult AddEnrollment([FromBody] EnrollmentRequestDto enrollment)
        {
            var _student = _context.Students.FirstOrDefault(e => e.Id == enrollment.StudentId);
            if (_student != null)
            {
                if (_student.Enrollment == null)
                {
                    _student.Enrollment = new List<Enrollment>();
                }
                _student.Enrollment.Add(new Enrollment
                {
                    Description = enrollment.Description,
                    ModuleName = enrollment.ModuleName,
                    Status = enrollment.Status,
                    Grade = enrollment.Grade
                });
                _context.SaveChanges();
                var enId = _student.Enrollment.LastOrDefault()?.Id ?? 0;
                return Ok(enId);
            }
            return BadRequest("Student not found");
        }

        [HttpDelete("enrollment")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult DeleteEnrollment(int id)
        {
            var _enrollment = _context.Enrollments.FirstOrDefault(e => e.Id == id);
            if (_enrollment != null)
            {
                _context.Enrollments.Remove(_enrollment);
                _context.SaveChanges();
                return Ok();
            }
            return BadRequest("Enrollment entry not found");
        }
    }
}
