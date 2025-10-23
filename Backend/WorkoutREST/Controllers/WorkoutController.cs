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
                .ToListAsync();

            return Ok(workouts);
        }

        [HttpPost]
        public async Task<ActionResult<Workout>> CreateWorkout([FromBody] WorkoutDto dto)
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

            return CreatedAtAction(nameof(GetWorkouts), new { id = workout.Id }, workout);
        }
    }
}