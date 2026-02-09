using MiniBNB.Models;

namespace MiniBNB.Dtos.Message.MessageRequest
{
    public class CreateConvsRequest
    {
        public required Guid ListingId {  get; set; }
        public required string Title { get; set; }

    }

}
