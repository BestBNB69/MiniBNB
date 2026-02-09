using System.Collections.Generic;
namespace MiniBNB.Models
{
    public class Conversation
    {
        public Guid Id { get; set; }

        public Guid ListingId { get; set; }
        public Listings Listing { get; set; } = null!;
        public string Title { get; set; } = string.Empty;

        // Navigation
        public ICollection<Messages> Messages { get; set; } = new List<Messages>();
    }
}