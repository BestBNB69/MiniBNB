using Azure.Core;
using Microsoft.AspNetCore.Identity.Data;
using Models.AppDbContext;
using MiniBNB.Dtos;
using System.Linq;


public class LoginService
{
    Users CreateUser(AppDbContext _db, MiniBNB.Dtos.LoginRequest request)
    {
        Users exists = _db.Users.First(u => u.EmailAddress == request.EmailAddress);
        if (exists != null)
        {
            return exists;
        }
        return null;
    }
}

