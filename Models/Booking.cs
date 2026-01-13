using System;

public class Bookings
{
    public int Id { get; set; }

    public int ListingId { get; set; }
    public Listings Listing { get; set; } = null!;

    public int UserId { get; set; }
    public Users User { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Status { get; set; } = null!;
}
