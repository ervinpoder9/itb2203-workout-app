using System;
using System.Collections.Generic;

namespace WorkoutREST.Models
{
    public class Workout
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? Name { get; set; } = string.Empty;
        public List<WorkoutExercise> Exercises { get; set; } = new();
        public string? Description { get; set; }
        public int UserId { get; set; }
        public AppUser User { get; set; }
    }
}