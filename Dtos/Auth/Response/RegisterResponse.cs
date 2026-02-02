namespace MiniBNB.Dtos.Auth.Response
{
    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string? token { get; set; }
        public string Message { get; set; } = "";
    }
}
