using Microsoft.AspNetCore.Http.HttpResults;

namespace MiniBNB.Dtos.Request
{
    public class LoginRequest
    {
        public string EmailAddress { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
    }
}

