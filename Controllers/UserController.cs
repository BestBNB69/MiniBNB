using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBNB.Dtos;
using MiniBNB.Dtos.Auth;
using Models.AppDbContext;
using MiniBNB.Models;
using Microsoft.AspNetCore.Authorization;
using MiniBNB.Dtos.Auth.Response;
using MiniBNB.Service;
using MiniBNB.Dtos.Auth.Request;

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
                RegisterResponse response = new RegisterResponse();
                Users user = _registerService.RegisterUser(registerRequest)!.User;

                var token = _jwtService.GenerateToken(user!.Id.ToString(), user.EmailAddress);

                return Ok(new RegisterResponse { Success = true, Message = "User created successfully.", token = token });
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
                return Ok(new { success = true, message = "User logged successfully.", jwt = token });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error creating user.", error = ex.Message });
            }
        }
    }
}
