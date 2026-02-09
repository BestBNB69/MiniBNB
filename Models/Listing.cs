
namespace MiniBNB.Models
{
    public class Listings
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public required string City { get; set; }
        public required string Address { get; set; }
        public string? PostalCode { get; set; }
        public required string Country { get; set; }

        public decimal Price { get; set; }
        public int? MaxPersons { get; set; } = null!;
        public int Size { get; set; }
        public bool Available { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public ICollection<Bookings>? Bookings { get; set; } = null;
        public ICollection<Conversation>? Conversations { get; set; } = null;
        public ICollection<ListingImages>? Images { get; set; } = null;
        public ICollection<UserHostRoles> UserHostRoles { get; set; } = new List<UserHostRoles>();
        public List<Locations>? LocationTags { get; set; } = null;
        public List<Equipments>? EquipmentTags { get; set; } = null;
        public List<Ratings>? Rating { get; set; } = null;
    }

    public enum Locations 
    {
        Plage,
        Montagne,
        Campagne,
        Ville,
        Historique,
        Luxe,
        Cabane,
    }

    public enum Equipments
    {
        TV,
        Cuisine,
        Piscine,
        Wifi,
        Climatisation,
        Chauffage,
        Parking,
        LaveLinge,
        SecheLinge,
        Cheminée,
        Jardin,
        Balcon,
        Terrasse,
        Ascenseur,
        SalleDeSport,
        Spa,
        AnimauxAcceptés,
        Refrigerateur,
        Vaisselle,
        Four,
        Congelateur,
        TableEtChaises,
        Shampooing,
    }
}

