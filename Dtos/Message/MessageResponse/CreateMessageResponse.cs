namespace MiniBNB.Dtos.Message.MessageResponse
{
    public class CreateMessageResponse
    {
        public Guid MessageId { get; set; }
        public string userName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
