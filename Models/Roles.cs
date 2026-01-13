using System.Collections.Generic;

public class Roles
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    // Navigation
    public ICollection<UserRoles> UserRoles { get; set; } = new List<UserRoles>();
}
