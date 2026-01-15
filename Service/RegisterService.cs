using Azure.Core;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using MiniBNB.Dtos;
using Models.AppDbContext;
using System.Linq;
using Microsoft.AspNetCore.Http;

public class RegisterService
{
    IActionResult GetUserByEmail(AppDbContext _db, MiniBNB.Dtos.RegisterRequest request){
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
            return StatusCodes(500, new { success = false, message = "Error creating user.", error = ex.Message });
        }
    }
}

