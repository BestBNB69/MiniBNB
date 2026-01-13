using System;
using System.Collections.Generic;

public class Listings
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Location { get; set; } = null!;

    public decimal Price { get; set; }

    public int Host { get; set; }
    public Users HostUser { get; set; } = null!;

    public int Size { get; set; }

    public bool Available { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<Bookings> Bookings { get; set; } = new List<Bookings>();
    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
}
