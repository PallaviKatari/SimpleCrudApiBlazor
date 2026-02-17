// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using SimpleCrudApi.Data;
using SimpleCrudApi.Models;
using System.Linq;

namespace SimpleCrudApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly DataContext _context;
        public AuthController(DataContext context) => _context = context;

        [HttpPost("login")]
        public IActionResult Login([FromBody] User login)
        {
            var user = _context.Users.FirstOrDefault(u =>
                u.Username == login.Username && u.Password == login.Password);
            if (user == null) return Unauthorized("Invalid credentials");
            return Ok(new { message = "Login successful", userId = user.Id });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User newUser)
        {
            if (_context.Users.Any(u => u.Username == newUser.Username))
                return BadRequest("Username already exists");

            _context.Users.Add(newUser);
            _context.SaveChanges();
            return Ok(newUser);
        }
    }
}
