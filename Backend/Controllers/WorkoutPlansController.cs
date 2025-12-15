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
    public class WorkoutPlansController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkoutPlansController(AppDbContext context)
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
        public async Task<ActionResult<IEnumerable<WorkoutPlanDto>>> GetWorkoutPlans()
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var plans = await _context.WorkoutPlans
                .Where(wp => wp.UserId == user.Id)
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
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var plan = await _context.WorkoutPlans
                .Where(wp => wp.Id == id && wp.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (plan == null) return NotFound();

            return Ok(new WorkoutPlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                ExerciseIds = plan.ExerciseIds,
                CreatedAt = plan.CreatedAt,
                IsFavorite = plan.IsFavorite
            });
        }

       [HttpGet("{id}/details")]
        public async Task<ActionResult<WorkoutPlanDto>> GetWorkoutPlanDetails(int id)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var plan = await _context.WorkoutPlans
                .Where(wp => wp.Id == id && wp.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (plan == null) return NotFound();

            var exerciseMap = await _context.Exercises
                .Where(e => plan.ExerciseIds.Contains(e.Id) && e.UserId == user.Id)
                .ToDictionaryAsync(e => e.Id);

            var exercises = new List<ExerciseDto>();

            foreach (var exerciseId in plan.ExerciseIds)
            {
                if (!exerciseMap.TryGetValue(exerciseId, out var ex))
                    continue;

                exercises.Add(new ExerciseDto
                {
                    Id = ex.Id,
                    Name = ex.Name,
                    Category = ex.Category,
                    Intensity = ex.Intensity
                });
            }

            return Ok(new WorkoutPlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Exercises = exercises
            });
        }

        [HttpPost]
        public async Task<ActionResult> CreateWorkoutPlan([FromBody] WorkoutPlanDto dto)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var plan = new WorkoutPlan
            {
                Name = dto.Name,
                Description = dto.Description,
                ExerciseIds = dto.ExerciseIds,
                CreatedAt = DateTime.UtcNow,
                UserId = user.Id
            };

            _context.WorkoutPlans.Add(plan);
            await _context.SaveChangesAsync();

            return Ok(new { id = plan.Id });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateWorkoutPlan(int id, [FromBody] WorkoutPlanDto dto)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var plan = await _context.WorkoutPlans
                .Where(wp => wp.Id == id && wp.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (plan == null) return NotFound();

            plan.Name = dto.Name;
            plan.Description = dto.Description;
            plan.ExerciseIds = dto.ExerciseIds;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteWorkoutPlan(int id)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var plan = await _context.WorkoutPlans
                .Where(wp => wp.Id == id && wp.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (plan == null) return NotFound();

            _context.WorkoutPlans.Remove(plan);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPatch("{id}/favorite")]
        public async Task<ActionResult> ToggleFavorite(int id)
        {
            var user = await GetUser();
            if (user == null) return Unauthorized();

            var plan = await _context.WorkoutPlans
                .Where(wp => wp.Id == id && wp.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (plan == null) return NotFound();

            plan.IsFavorite = !plan.IsFavorite;
            await _context.SaveChangesAsync();

            return Ok(new { isFavorite = plan.IsFavorite });
        }
    }
}
