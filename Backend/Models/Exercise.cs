namespace WorkoutREST.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Weight { get; set; }
        public string? Reps { get; set; }
        public string? RepsInReserve { get; set; }
        public string? Distance { get; set; }
        public string? Sets { get; set; }
        public string? Time { get; set; }
        public string? Category { get; set; }
        public string? Intensity { get; set; }
        public string? Description { get; set; }
        public string? Comments { get; set; }
        public int? WorkoutId { get; set; }
        public Workout? Workout { get; set; }
        public int UserId { get; set; }
        public AppUser? User { get; set; }
    }
}
