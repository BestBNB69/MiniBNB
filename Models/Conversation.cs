using System.Collections.Generic;

public class Conversation
{
    public int Id { get; set; }

    public int ListingId { get; set; }
    public Listings Listing { get; set; } = null!;

    // Navigation
    public ICollection<Messages> Messages { get; set; } = new List<Messages>();
}
