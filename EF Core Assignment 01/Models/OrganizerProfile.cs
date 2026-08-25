namespace EF_Core_Assignment_01.Models;
public class OrganizerProfile
{
    public int Id { get; set; }
    public int OrganizerId { get; set; }
    public string? Bio { get; set; }
    public string?  WebsitUrl { get; set; }
    public string?  LogoUrl { get; set; }
    public Organizer Organizer { get; set; } = default!;

}
