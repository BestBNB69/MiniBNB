using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using MiniBNB.Dtos.Response;
using Models.AppDbContext;
using System.Linq;


public class LoginService
{
    private readonly PasswordHasher<Users> _passwordHasher;
    private readonly AppDbContext _db;
    public LoginService(AppDbContext db)
    {
        _passwordHasher = new PasswordHasher<Users>();
        _db = db;
    }
    public bool VerifyPassword(Users user, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Success;
    }
    public LoginResponse UserExistsWithValidPassword(MiniBNB.Dtos.Request.LoginRequest request)
    {
        Users user = _db.Users.First(u => u.EmailAddress == request.EmailAddress);
        LoginResponse response = new LoginResponse { };

        if (user != null)
        {
            response.user = user; 
            if (VerifyPassword(user, request.PasswordHash)){
                response.ValidUser = true;
                return response;
            }
        }
        return response;
    }
}

