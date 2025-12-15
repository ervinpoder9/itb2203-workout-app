using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutREST.Data;
using WorkoutREST.Models;
using WorkoutREST.DTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace WorkoutREST.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public class WorkoutController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkoutController(AppDbContext context)
        {
            _context = context;
        }

        private async Task<AppUser?> GetUser()
        {
            var idClaim = User.FindFirst("userId")?.Value;
            if (idClaim == null) return null;

            var userId = int.Parse(idClaim);
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetWorkouts()
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var workouts = await _context.Workouts
                .Where(w => w.UserId == user.Id)
                .Include(w => w.Exercises)
                .OrderByDescending(w => w.Date)
                .Select(w => new
                {
                    w.Id,
                    w.Name,
                    w.Date,
                    Exercises = w.Exercises.Select(e => new
                    {
                        e.Id,
                        e.Name,
                        e.Weight,
                        e.Reps,
                        e.Sets,
                        e.Time,
                        e.Distance
                    }).ToList()
                })
                .ToListAsync();

            return Ok(workouts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetWorkoutById(int id)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var workout = await _context.Workouts
                .Where(w => w.Id == id && w.UserId == user.Id)
                .Include(w => w.Exercises)
                .Select(w => new
                {
                    w.Id,
                    w.Name,
                    w.Date,
                    Exercises = w.Exercises.Select(e => new
                    {
                        e.Id,
                        e.Name,
                        e.Weight,
                        e.Reps,
                        e.Sets,
                        e.Time,
                        e.Distance
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (workout == null)
                return NotFound("Workout not found");

            return Ok(workout);
        }

        [HttpPost]
        public async Task<ActionResult> CreateWorkout([FromBody] WorkoutDto dto)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var workout = new Workout
            {
                Name = dto.Name ?? "", 
                Date = DateTime.UtcNow,
                UserId = user.Id,
                Exercises = new List<WorkoutExercise>()
            };

            foreach (var e in dto.Exercises)
            {
                workout.Exercises.Add(new WorkoutExercise
                {
                    Name = e.Name ?? "",
                    Weight = e.Weight ?? "",
                    Reps = e.Reps ?? "",
                    Sets = e.Sets ?? "",
                    Time = e.Time ?? "",
                    UserId = user.Id,
                    Distance = e.Distance ?? "",
                });
            }

             _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Workout saved successfully", workoutId = workout.Id });
        }


        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateWorkout(int id, [FromBody] WorkoutDto dto)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var workout = await _context.Workouts
                .Include(w => w.Exercises)
                .Where(w => w.Id == id && w.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (workout == null)
                return NotFound("Workout not found");

            if (dto.Date.HasValue)
                workout.Date = dto.Date.Value;

            if (!string.IsNullOrEmpty(dto.Name))
                workout.Name = dto.Name;

            _context.WorkoutExercises.RemoveRange(workout.Exercises);

            workout.Exercises = dto.Exercises.Select(e => new WorkoutExercise
            {
                Name = e.Name ?? "",
                Weight = e.Weight ?? "",
                Reps = e.Reps ?? "",
                Sets = e.Sets ?? "",
                Time = e.Time ?? "",
                UserId = user.Id,
                WorkoutId = workout.Id,
                Distance = e.Distance ?? ""
            }).ToList();

            await _context.SaveChangesAsync();
            return Ok(new { message = "Workout updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteWorkout(int id)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var workout = await _context.Workouts
                .Include(w => w.Exercises)
                .Where(w => w.Id == id && w.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (workout == null)
                return NotFound("Workout not found");

            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Workout deleted successfully" });
        }

        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentWorkouts()
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var workouts = await _context.Workouts
                .Where(w => w.UserId == user.Id)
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