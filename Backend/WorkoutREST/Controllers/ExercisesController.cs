using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutREST.Data;
using WorkoutREST.Models;
using WorkoutREST.DTOs;

namespace WorkoutREST.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExercisesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExercisesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/exercises
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetExercises()
        {
            var exercises = await _context.Exercises
                .Select(exercise => new ExerciseDto
                {
                    Id = exercise.Id,
                    Name = exercise.Name,
                    Reps = exercise.Reps,
                    Sets = exercise.Sets,
                    Time = exercise.Time,
                    Weight = exercise.Weight,
                    Category = exercise.Category,
                    Intensity = exercise.Intensity,
                    Description = exercise.Description,
                    Comments = exercise.Comments
                })
                .ToListAsync();


            return Ok(exercises);
        }

        // GET: api/exercises/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ExerciseDto>> GetExercise(int id)
        {
            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise == null) return NotFound("Exercise not found");

            var dto = new ExerciseDto
            {
                Id = exercise.Id,
                Name = exercise.Name,
                Reps = exercise.Reps,
                Sets = exercise.Sets,
                Time = exercise.Time,
                Weight = exercise.Weight,
                Category = exercise.Category,
                Intensity = exercise.Intensity,
                Description = exercise.Description,
                Comments = exercise.Comments
            };

            return Ok(dto);
        }

        // POST: api/exercises
        [HttpPost]
        public async Task<ActionResult> CreateExercise([FromBody] ExerciseDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var exercise = new Exercise
            {
                Name = dto.Name,
                Reps = dto.Reps,
                Sets = dto.Sets,
                Time = dto.Time,
                Weight = dto.Weight,
                Category = dto.Category,
                Intensity = dto.Intensity,
                Description = dto.Description,
                Comments = dto.Comments,
                WorkoutId = null
            };

            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exercise created successfully", id = exercise.Id });
        }

        // PUT: api/exercises/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateExercise(int id, [FromBody] ExerciseDto dto)
        {
            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise == null) return NotFound("Exercise not found");

            // Kõik POST väljad ka PUT meetodis
            exercise.Name = dto.Name;
            exercise.Reps = dto.Reps;
            exercise.Sets = dto.Sets;
            exercise.Time = dto.Time;
            exercise.Weight = dto.Weight;
            exercise.Category = dto.Category;
            exercise.Intensity = dto.Intensity;
            exercise.Description = dto.Description;
            exercise.Comments = dto.Comments;

            _context.Exercises.Update(exercise);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exercise updated successfully" });
        }


        // DELETE: api/exercises/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteExercise(int id)
        {
            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise == null) return NotFound("Exercise not found");

            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exercise deleted successfully" });
        }
    }
}