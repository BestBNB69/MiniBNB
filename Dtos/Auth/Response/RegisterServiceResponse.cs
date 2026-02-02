using MiniBNB.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MiniBNB.Dtos.Auth.Response
{
    public class RegisterServiceResponse
    {
        public bool Success { get; init; }

        public Users? User { get; set; }
        public string? Error { get; init; }
    }

}