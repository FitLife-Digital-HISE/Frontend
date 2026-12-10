namespace Frontend.Models;

public class PersonalTraining
{
    public int Id { get; set; }
    public PtStatus Status { get; set; }
    public int MemberId { get; set; }
    public int CoachId { get; set; }
    public int DaysPerWeek { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public string Location { get; set; } = "";

    public enum PtStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}