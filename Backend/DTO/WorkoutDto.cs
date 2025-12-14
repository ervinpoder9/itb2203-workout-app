using System;
using System.Collections.Generic;

namespace WorkoutREST.DTOs
{
    public class WorkoutDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public List<ExerciseDto> Exercises { get; set; } = new();
    }
}
