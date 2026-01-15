using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace MiniBNB.Dtos.Response
{
    public class LoginResponse
    {
        public Users? user { get; set; }
        public bool ValidUser { get; set; } = false;
    }
}
