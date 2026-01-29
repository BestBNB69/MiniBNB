using System.Collections.Generic;
namespace MiniBNB.Models
{
    public class Conversation
    {
        public Guid Id { get; set; }

        public Guid ListingId { get; set; }
        public Listings Listing { get; set; } = null!;

        // Navigation
        public ICollection<Messages> Messages { get; set; } = new List<Messages>();
    }
}