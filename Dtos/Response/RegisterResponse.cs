using Microsoft.AspNetCore.Http.HttpResults;

namespace MiniBNB.Dtos.Response
{
    public class RegisterResponse
    {
        public bool Success { get; init; }
        public string? Error { get; init; }
    }

}