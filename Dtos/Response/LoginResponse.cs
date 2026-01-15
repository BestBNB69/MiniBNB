using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace MiniBNB.Dtos.Response
{
    public class LoginResponse
    {
        public bool ValidUser { get; set; } = false;
    }
}
