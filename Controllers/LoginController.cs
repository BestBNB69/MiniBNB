using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBNB.Dtos;
using Models.AppDbContext;

namespace MiniBNB.Controllers
{
    [ApiController]
    [Route("api")]
    public class LoginController
    {
        private readonly AppDbContext _db;

        public LoginController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("login")]
        public async Task CanConnect(LoginRequest request)
        {
        }
    }
}
