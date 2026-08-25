using EF_Core_Assignment_01.Enums;

namespace EF_Core_Assignment_01.Models;
public class Badge
{
    public int Id { get; set; }
    public string BadgeNumber{ get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public BadgeTier Tier { get; set; }
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = default!;

}
