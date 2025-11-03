using System.Collections.Generic;

namespace WorkoutREST.DTOs
{
    public class WorkoutDto
    {
        public List<ExerciseDto> Exercises { get; set; }
    }
}