
namespace MiniBNB.Models
{
    public class Listings
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public required string City { get; set; }
        public string? PostalCode { get; set; }
        public required string Country { get; set; }

        public decimal Price { get; set; }

        public Guid Host { get; set; }
        public Users HostUser { get; set; } = null!;

        public int Size { get; set; }
        public bool Available { get; set; }
        public bool Rating { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation
        public ICollection<Bookings> Bookings { get; set; } = new List<Bookings>();
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public ICollection<ListingImages> Images { get; set; } = new List<ListingImages>();
        public List<Locations> LocationTags { get; set; } = new List<Locations>();
        public List<Equipments> EquipmentTags { get; set; } = new List<Equipments>();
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

