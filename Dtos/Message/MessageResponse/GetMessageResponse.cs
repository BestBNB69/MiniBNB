namespace MiniBNB.Dtos.Message.MessageResponse
{
    public class GetMessageResponse
    {
        public Guid MessageId { get; set; }
        public required UserInfo UserInfo { get; set; }
        public required string Content { get; set; } = string.Empty;
        public bool Owner { get; set; } = false;
        public DateTime CreatedAt { get; set; }
    }

    public class UserInfo
    {
        public Guid UserId { get; set; }
        public required string UserName { get; set; }
        public required string UserEmail { get; set; }
    }
}
