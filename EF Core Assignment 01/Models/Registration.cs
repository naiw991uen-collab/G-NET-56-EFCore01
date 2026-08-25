namespace EF_Core_Assignment_01.Models;
public class Registration
{
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = default!;
    public int EventId { get; set; }
    public Event Event { get; set; } = default!;


    public string?  Note  { get; set; }
    public DateTime RegisteredAt { get; set; }
}
