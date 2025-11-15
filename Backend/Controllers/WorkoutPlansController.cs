using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutREST.Data;
using WorkoutREST.Models;
using WorkoutREST.DTOs;

namespace WorkoutREST.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkoutPlansController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkoutPlansController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkoutPlanDto>>> GetWorkoutPlans()
        {
            var plans = await _context.WorkoutPlans
                .OrderByDescending(wp => wp.CreatedAt)
                .Select(wp => new WorkoutPlanDto
                {
                    Id = wp.Id,
                    Name = wp.Name,
                    Description = wp.Description,
                    ExerciseIds = wp.ExerciseIds,
                    CreatedAt = wp.CreatedAt,
                    IsFavorite = wp.IsFavorite
                })
                .ToListAsync();

            return Ok(plans);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkoutPlanDto>> GetWorkoutPlan(int id)
        {
            var plan = await _context.WorkoutPlans.FindAsync(id);
            if (plan == null) return NotFound(new { error = "Workout plan not found" });

            var dto = new WorkoutPlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                ExerciseIds = plan.ExerciseIds,
                CreatedAt = plan.CreatedAt,
                IsFavorite = plan.IsFavorite
            };

            return Ok(dto);
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult> GetWorkoutPlanDetails(int id)
        {
            var plan = await _context.WorkoutPlans.FindAsync(id);
            if (plan == null) return NotFound(new { error = "Workout plan not found" });

            var exercises = new List<ExerciseDto>();

            foreach (var exerciseId in plan.ExerciseIds)
            {
                var exercise = await _context.Exercises
                    .Where(e => e.Id == exerciseId)
                    .Select(e => new ExerciseDto
                    {
                        Id = e.Id,
                        Name = e.Name,
                        Category = e.Category,
                        Intensity = e.Intensity,
                        Weight = e.Weight,
                        Reps = e.Reps,
                        Sets = e.Sets,
                        Time = e.Time,
                        Description = e.Description,
                        Comments = e.Comments
                    })
                    .FirstOrDefaultAsync();

                if (exercise != null)
                {
                    exercises.Add(exercise);
                }
            }

            var result = new
            {
                Id = plan.Id,
                Name = plan.Name,
                Exercises = exercises
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateWorkoutPlan([FromBody] WorkoutPlanDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var plan = new WorkoutPlan
            {
                Name = dto.Name,
                Description = dto.Description,
                ExerciseIds = dto.ExerciseIds,
                CreatedAt = DateTime.UtcNow
            };

            _context.WorkoutPlans.Add(plan);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkoutPlan), new { id = plan.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateWorkoutPlan(int id, [FromBody] WorkoutPlanDto dto)
        {
            var plan = await _context.WorkoutPlans.FindAsync(id);
            if (plan == null) return NotFound(new { error = "Workout plan not found" });

            plan.Name = dto.Name;
            plan.Description = dto.Description;
            plan.ExerciseIds = dto.ExerciseIds;

            _context.WorkoutPlans.Update(plan);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Workout plan updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteWorkoutPlan(int id)
        {
            var plan = await _context.WorkoutPlans.FindAsync(id);
            if (plan == null) return NotFound(new { error = "Workout plan not found" });

            _context.WorkoutPlans.Remove(plan);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Workout plan deleted successfully" });
        }

        [HttpPatch("{id}/favorite")]
        public async Task<ActionResult> ToggleFavorite(int id)
        {
            var plan = await _context.WorkoutPlans.FindAsync(id);
            if (plan == null) return NotFound(new { error = "Workout plan not found" });

            plan.IsFavorite = !plan.IsFavorite;

            _context.WorkoutPlans.Update(plan);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Favorite status updated", isFavorite = plan.IsFavorite });
        }
    }
}