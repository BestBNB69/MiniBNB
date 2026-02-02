namespace MiniBNB.Models
{
    public class Cohosts
    {
        public Guid Id { get; set; }

        public Guid HostId { get; set; }
        public Users Host { get; set; } = null!;

        public Guid UserId { get; set; }
        public Users User { get; set; } = null!;
    }
}