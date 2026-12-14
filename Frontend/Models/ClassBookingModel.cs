namespace Frontend.Models;

public class ClassBookingModel
{
    public int Id { get; set; }
    public string Status { get; set; } = "Booked";
    public int ClassId { get; set; }
    public int MemberId { get; set; }
}