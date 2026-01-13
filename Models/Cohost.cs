public class Cohosts
{
    public int Id { get; set; }

    public int HostId { get; set; }
    public Users Host { get; set; } = null!;

    public int UserId { get; set; }
    public Users User { get; set; } = null!;
}
