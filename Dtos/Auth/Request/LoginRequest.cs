using Microsoft.AspNetCore.Http.HttpResults;

namespace MiniBNB.Dtos.Auth.Request
{
    public class LoginRequest
    {
        public string EmailAddress { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool RememberMe { get; set; } = false;
    }
}

