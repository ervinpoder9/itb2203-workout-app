using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkoutREST.Data;
using WorkoutREST.Models;
using WorkoutREST.DTOs;

namespace WorkoutREST.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkoutController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkoutController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Workout>>> GetWorkouts()
        {
            var workouts = await _context.Workouts
                .Include(w => w.Exercises)
                .OrderByDescending(w => w.Date)
                .Select(w => new
                {
                    w.Id,
                    w.Date,
                    Exercises = w.Exercises.Select(e => new
                    {
                        e.Id,
                        e.Name,
                        e.Weight,
                        e.Reps,
                        e.Sets,
                        e.Time
                    }).ToList()
                })
                .ToListAsync();

            return Ok(workouts);
        }

        [HttpPost]
        public async Task<ActionResult> CreateWorkout([FromBody] WorkoutDto dto)
        {
            if (dto == null || dto.Exercises == null || !dto.Exercises.Any())
                return BadRequest("Invalid workout data");

            var workout = new Workout
            {
                Date = System.DateTime.UtcNow,
                Exercises = dto.Exercises.Select(e => new Exercise
                {
                    Name = e.Name,
                    Weight = e.Weight,
                    Reps = e.Reps,
                    Sets = e.Sets,
                    Time = e.Time
                }).ToList()
            };

            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();

            // Return simple success response instead of the full workout object
            return Ok(new { message = "Workout saved successfully", workoutId = workout.Id });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteWorkout(int id)
        {
            var workout = await _context.Workouts
                .Include(w => w.Exercises)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (workout == null)
                return NotFound("Workout not found");

            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Workout deleted successfully" });
        }
        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentWorkouts()
        {
            var workouts = await _context.Workouts
                .Include(w => w.Exercises)
                .OrderByDescending(w => w.Date)
                .Take(7)
                .Select(w => new
                {
                    w.Id,
                    Date = w.Date.ToString("yyyy-MM-dd"),
                    Time = w.Date.ToString("HH:mm"),
                    ExerciseCount = w.Exercises.Count
                })
                .ToListAsync();

            return Ok(workouts);
}
    }
    
}