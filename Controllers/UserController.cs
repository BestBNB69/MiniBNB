using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBNB.Dtos.Request;
using Models.AppDbContext;
using MiniBNB.Service;
using MiniBNB.Dtos.Response;

namespace MiniBNB.Controllers
{
    [ApiController]
    [Route("api/Users")]
    public class UserController : ControllerBase
    {
        private readonly RegisterService _registerService;
        private readonly LoginService _loginService;
        private readonly JwtService _jwtService;

        public UserController(RegisterService registerService, LoginService loginService, JwtService jwtService)
        {
            _registerService = registerService;
            _loginService = loginService;
            _jwtService = jwtService;

        }

        [HttpPost("Register")]
        public IActionResult RegisterUser(RegisterRequest request)
        {
            try
            {
                RegisterRequest registerRequest = new RegisterRequest
                {
                    Name = request.Name,
                    EmailAddress = request.EmailAddress,
                    PasswordHash = request.PasswordHash
                };
                _registerService.RegisterUser(registerRequest);
                return Ok(new { success = true, message = "User created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error creating user.", error = ex.Message });
            }
        }

        [HttpPost("Login")]
        public IActionResult LoginUser(LoginRequest request)
        {
            try
            {
                LoginRequest loginRequest = new LoginRequest
                {
                    EmailAddress = request.EmailAddress,
                    PasswordHash = request.PasswordHash
                };
                LoginResponse response = _loginService.UserExistsWithValidPassword(loginRequest);
                if (!response.ValidUser)
                    return Unauthorized(new { success = false, message = "Invalid email or password." });
                
                var token = _jwtService.GenerateToken(response!.user!.Id.ToString(), response.user.EmailAddress);
                return Ok(new { success = true, message = "User logged successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error while logging user.", error = ex.Message });
            }
        }
    }
}
