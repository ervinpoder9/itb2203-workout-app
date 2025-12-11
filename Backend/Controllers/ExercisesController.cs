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

    public class ExercisesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExercisesController(AppDbContext context)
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
        public async Task<ActionResult<IEnumerable<Exercise>>> GetExercises()
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var exercises = await _context.Exercises
                .Where(e => e.UserId == user.Id)
                .ToListAsync();

            return Ok(exercises);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExerciseDto>> GetExercise(int id)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var exercise = await _context.Exercises
                .Where(e => e.Id == id && e.UserId == user.Id)
                .FirstOrDefaultAsync();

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

        [HttpPost]
        public async Task<ActionResult> CreateExercise([FromBody] ExerciseDto dto)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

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
                UserId = user.Id
            };

            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exercise created successfully", id = exercise.Id });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateExercise(int id, [FromBody] ExerciseDto dto)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var exercise = await _context.Exercises
                .Where(e => e.Id == id && e.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (exercise == null) return NotFound("Exercise not found");

            exercise.Name = dto.Name;
            exercise.Reps = dto.Reps;
            exercise.Sets = dto.Sets;
            exercise.Time = dto.Time;
            exercise.Weight = dto.Weight;
            exercise.Category = dto.Category;
            exercise.Intensity = dto.Intensity;
            exercise.Description = dto.Description;
            exercise.Comments = dto.Comments;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Exercise updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteExercise(int id)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var exercise = await _context.Exercises
                .Where(e => e.Id == id && e.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (exercise == null) return NotFound("Exercise not found");

            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Exercise deleted successfully" });
        }

        [HttpGet("history/last3")]
        public async Task<ActionResult<IEnumerable<object>>> GetExerciseHistoryLast3([FromQuery] string name)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var allHistory = await _context.WorkoutExercises
                .Include(we => we.Workout)
                .Where(we => we.UserId == user.Id)
                .ToListAsync();

            var historyRaw = allHistory
                .Where(we => we.Name.Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(we => we.Workout.Date)
                .Take(3)
                .ToList();

            var history = historyRaw.Select(we =>
            {
                var weights = (we.Weight ?? "").Split(',', StringSplitOptions.None);
                var reps = (we.Reps ?? "").Split(',', StringSplitOptions.None);
                var times = (we.Time ?? "").Split(',', StringSplitOptions.None);
                var distances = (we.Distance ?? "").Split(',', StringSplitOptions.None);

                var maxCount = Math.Max(weights.Length, Math.Max(reps.Length, Math.Max(times.Length, distances.Length)));
                // If all are empty strings (length 1 but content ""), treat as 0 sets if real data is missing?
                // But Split of "" gives [""] length 1.
                // If it was empty in DB, it should be empty array.
                if (weights.Length == 1 && string.IsNullOrEmpty(weights[0]) &&
                    reps.Length == 1 && string.IsNullOrEmpty(reps[0]))
                {
                     maxCount = 0;
                }

                var setList = new List<object>();
                for (int i = 0; i < maxCount; i++)
                {
                    setList.Add(new
                    {
                        weight = weights.ElementAtOrDefault(i),
                        reps = reps.ElementAtOrDefault(i),
                        time = times.ElementAtOrDefault(i),
                        distance = distances.ElementAtOrDefault(i)
                    });
                }

                return new
                {
                    date = we.Workout.Date,
                    sets = setList
                };
            });

            return Ok(history);
        }

        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<object>>> GetExerciseHistory([FromQuery] string name)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var allHistory = await _context.WorkoutExercises
                .Include(we => we.Workout)
                .Where(we => we.UserId == user.Id)
                .ToListAsync();

            var history = allHistory
                .Where(we => we.Name.Trim().Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(we => we.Workout.Date)
                .Select(we => new
                {
                    Date = we.Workout.Date,
                    Weight = we.Weight,
                    Reps = we.Reps,
                    Sets = we.Sets
                })
                .ToList();

            return Ok(history);
        }
    }
}
