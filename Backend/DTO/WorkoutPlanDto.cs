using System.ComponentModel;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace WorkoutREST.DTOs
{
    public class WorkoutPlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<int> ExerciseIds { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public bool IsFavorite { get; set; }
        public List<ExerciseDto> Exercises { get; set; } = new();
    }
}