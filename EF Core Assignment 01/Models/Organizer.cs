using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Core_Assignment_01.Models;

[Table("Organizers")]
public class Organizer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? CompanyName { get; set; }

    [Required]
    public bool IsVerified { get; set; }

    public OrganizerProfile? Profile { get; set; }
    public ICollection<Event> Events { get; set; } = new List<Event>();

}
