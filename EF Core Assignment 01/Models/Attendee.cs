using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Core_Assignment_01.Models;

[Table("Attendees")]
public class Attendee
{
    [Key]
    public int Id { get; set; }


    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;


    [Required]
    public Address HomeAddress { get; set; } = default!;

    public Badge? Badge { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

}
