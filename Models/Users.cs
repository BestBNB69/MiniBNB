using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace MiniBNB.Models
{
    public class Users
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string EmailAddress { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<UserHostRoles> HostRoles { get; set; } = new List<UserHostRoles>();
        public ICollection<UserHostRoles> CoHostRoles { get; set; } = new List<UserHostRoles>(); public ICollection<RefreshJWT> RefreshTokens { get; set; } = new List<RefreshJWT>();
        public ICollection<Bookings> Bookings { get; set; } = new List<Bookings>();
        public ICollection<Messages> Messages { get; set; } = new List<Messages>();
        public ICollection<Ratings> Rating { get; set; } = new List<Ratings>();

    }
}