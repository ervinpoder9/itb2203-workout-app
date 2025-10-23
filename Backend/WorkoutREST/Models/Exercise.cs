namespace WorkoutREST.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Weight { get; set; }
        public string Reps { get; set; }
        public string Sets { get; set; }
        public string Time { get; set; }
        public int WorkoutId { get; set; }
        public Workout Workout { get; set; }
    }
}