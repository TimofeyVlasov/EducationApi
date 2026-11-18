using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DbContexts;
using WebAPI.Models.DTO;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "admin")]
    public class AdministrationController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public AdministrationController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet("getusers")]
        public IActionResult GetUsers()
        {
            var users = _context.Users
                .OrderBy(user => user.Id)
                .Select(user => new { user.Id, user.Login, user.Role })
                .ToList();
            return Ok(users);
        }

        [HttpPatch("setrole")]
        public IActionResult SetUserRole([FromBody] SetRoleRequestDto request)
        {
            if (request.RoleName != "admin" && request.RoleName != "manager" && request.RoleName != "user")
            {
                return BadRequest("Invalid role");
            }

            var user = _context.Users.FirstOrDefault(user => user.Id == request.UserId);
            if (user == null)
            {
                return NotFound("User not found");
            }

            user.Role = request.RoleName;
            _context.SaveChanges();
            return Ok();
        }
    }
}
