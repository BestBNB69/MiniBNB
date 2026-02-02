using Microsoft.AspNetCore.Http.HttpResults;


namespace MiniBNB.Dtos.Auth.Request
{
    public class RegisterRequest
    {
        public string Name { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
    }
}

