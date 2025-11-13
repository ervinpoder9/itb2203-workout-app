using System;
using System.Collections.Generic;

namespace WorkoutREST.DTOs
{
    public class WorkoutDto
    {
        public DateTime? Date { get; set; }
        public List<ExerciseDto> Exercises { get; set; } = new();
    }
}
