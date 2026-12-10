namespace Frontend.Models;

public class TrainingData
{
    public int Id { get; set; }
    public int? TrainingSessionId { get; set; }
    public double AveragePulse { get; set; }
    public double Weight { get; set; }
    public DateTime TimeOfDay { get; set; }
    public double Distance { get; set; }
    public string ExerciseType { get; set; } = "";
}