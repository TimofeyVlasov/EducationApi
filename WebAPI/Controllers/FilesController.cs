using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.DbContexts;
using WebAPI.Models.DTO;
using WebAPI.Models.Students;

namespace WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("files")]
    public class FilesController : ControllerBase
    {
        const string FILES_DIRECTORY = "filesStorage";
        private ApplicationContext _context;
        public FilesController()
        {
            _context = new ApplicationContext();
        }

        [HttpPost("download")]
        public IActionResult DownloadFile([FromBody] DownloadFileRequestDto downloadFileRequestDto)
        {
            try
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), FILES_DIRECTORY);
                if (!Directory.Exists(path))
                {
                    return BadRequest("File not found");
                }
                var fileBytes = System.IO.File.ReadAllBytes(Path.Combine(path, downloadFileRequestDto.SystemName));
                return File(fileBytes, "application/octet-stream", downloadFileRequestDto.DisplayName);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("upload")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult UploadFile([FromBody] FileRequestDto fileDto)
        {
            try
            {
                var student = _context.Students.Include(e => e.UserFiles)
                    .FirstOrDefault(e => e.Id == fileDto.StudentId);
                if (student == null)
                {
                    return BadRequest("User not found");
                }

                var path = Path.Combine(Directory.GetCurrentDirectory(), FILES_DIRECTORY);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var fileBytes = Convert.FromBase64String(fileDto.FileString);
                var systemFileName = Guid.NewGuid().ToString();
                System.IO.File.WriteAllBytes(Path.Combine(path, systemFileName), fileBytes);

                if (student.UserFiles == null)
                {
                    student.UserFiles = new List<UserFile>();
                }

                student.UserFiles.Add(new UserFile
                {
                    DisplayName = fileDto.FileName,
                    SystemName = systemFileName
                });

                _context.SaveChanges();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("delete")]
        [Authorize(Roles = "admin, manager")]
        public IActionResult DeleteFile(string systemName)
        {
            try
            {
                var file = _context.UserFiles.FirstOrDefault(f => f.SystemName == systemName);
                if (file == null)
                {
                    return BadRequest("File not found");
                }

                var path = Path.Combine(Directory.GetCurrentDirectory(), FILES_DIRECTORY);
                System.IO.File.Delete(Path.Combine(path, file.SystemName));
                _context.UserFiles.Remove(file);
                _context.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
