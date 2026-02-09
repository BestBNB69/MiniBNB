using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models.AppDbContext;
using MiniBNB.Models;
using System.Net.Mail;
using MiniBNB.Dtos.Auth.Request;
using MiniBNB.Dtos.Auth.Response;


namespace MiniBNB.Service
{
    public class RegisterService
    {
        private readonly PasswordHasher<Users> _passwordHasher;
        private readonly AppDbContext _db;
        public RegisterService(AppDbContext db)
        {
            _passwordHasher = new PasswordHasher<Users>();
            _db = db;
        }
        public RegisterServiceResponse RegisterUser( RegisterRequest request)
        {
            try
            {
                var newUser = new Users
                {
                    Name = request.Name,
                    EmailAddress = request.EmailAddress,
                    PasswordHash = request.PasswordHash
                };
                newUser.PasswordHash = _passwordHasher.HashPassword(newUser, request.PasswordHash);
                _db.Add(newUser);

                var newRole = new UserHostRoles
                {
                    Id = Guid.NewGuid(),
                    HostId = newUser.Id,
                    Role = RolesEnum.User,
                    Permissions = null,
                    ListingId = null,
                    CoHostId = null
                };

                _db.Add(newRole);
                _db.SaveChanges();

                return new RegisterServiceResponse { Success = true, Error = null, User = newUser };
            }
            catch (Exception ex)
            {
                return new RegisterServiceResponse { Success = false, Error = ex.Message };
            }
        }
    }



}