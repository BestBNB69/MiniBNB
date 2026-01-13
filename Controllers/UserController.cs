using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBNB.Dtos;
using Models.AppDbContext;

namespace MiniBNB.Controllers
{
    [ApiController]
    [Route("api/test-db")]
    public class TestDbController : ControllerBase
    {
        private readonly AppDbContext _db;

        // DbContext is injected HERE
        public TestDbController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("can-connect")]
        public async Task<IActionResult> CanConnect()
        {
            bool canConnect = await _db.Database.CanConnectAsync();
            return Ok(new
            {
                success = canConnect
            });
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateDatabase(CreateUserRequest request)
        {
            try
            {
                Users newUser = new Users
                {
                    Name = request.Name,
                    EmailAddress = request.EmailAddress,
                    PasswordHash = request.PasswordHash
                };
                _db.Add(newUser);
                _db.SaveChanges();
                return Ok(new { success = true, message = "User created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error creating user.", error = ex.Message });
            }
        }
    }
}
