using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniBNB.Dtos.Response;
using Models.AppDbContext;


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
        public RegisterServiceResponse RegisterUser( Dtos.Request.RegisterRequest request)
        {
            try
            {
                var newUser = new Users
                {
                    Name = request.Name,
                    EmailAddress = request.EmailAddress
                };
                newUser.PasswordHash = _passwordHasher.HashPassword(newUser, request.PasswordHash);
                _db.Add(newUser);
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