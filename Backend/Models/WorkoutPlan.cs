namespace WorkoutREST.Models
{
    public class WorkoutPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<int> ExerciseIds { get; set; } = new();
        public bool IsFavorite { get; set; } = false;
        public int UserId { get; set; }
        public AppUser User { get; set; }

    }
}