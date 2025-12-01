using WorkoutREST.Models;

public class WorkoutExercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Weight { get; set; } = string.Empty;
    public string Reps { get; set; } = string.Empty;
    public string Sets { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string? RepsInReserve { get; set; } = string.Empty;
    public string? Distance { get; set; } = string.Empty;
    public int WorkoutId { get; set; }
    public Workout Workout { get; set; }
    public int UserId { get; set; }
    public AppUser User { get; set; }

}
