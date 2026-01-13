using System;
using System.Collections.Generic;

public class Users
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string EmailAddress { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<UserRoles> UserRoles { get; set; } = new List<UserRoles>();
    public ICollection<RefreshJWT> RefreshTokens { get; set; } = new List<RefreshJWT>();
    public ICollection<Listings> Listings { get; set; } = new List<Listings>();
    public ICollection<Bookings> Bookings { get; set; } = new List<Bookings>();
    public ICollection<Messages> Messages { get; set; } = new List<Messages>();
}
