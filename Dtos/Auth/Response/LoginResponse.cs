using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace MiniBNB.Dtos.Auth.Response
{
    public class LoginResponse
    {
        public Models.Users? user { get; set; }
        public bool ValidUser { get; set; } = false;
    }
}
