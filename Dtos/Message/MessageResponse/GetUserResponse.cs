namespace MiniBNB.Dtos.Message.MessageResponse
{
    public class GetUserResponse
    {
        public Guid UserId { get; set; }
        public required string UserName { get; set; }
        public required string UserEmail { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
