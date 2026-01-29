using Microsoft.AspNetCore.Http.HttpResults;

<<<<<<<< HEAD:Dtos/Request/RegisterRequest.cs
namespace MiniBNB.Dtos.Request
========
namespace MiniBNB.Dtos.Auth.Request
>>>>>>>> faab084 (fix : Rebuilded jwt login and register logic because they were broken for some reason):Dtos/Auth/Request/RegisterRequest.cs
{
    public class RegisterRequest
    {
        public string Name { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
    }
}

