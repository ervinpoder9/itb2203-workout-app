using Microsoft.AspNetCore.Mvc;
using WorkoutREST.Models;
using WorkoutREST.Services;

namespace WorkoutREST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkoutController : ControllerBase
    {
        private readonly WorkoutService _service = new();

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var workout = _service.GetById(id);
            return workout == null ? NotFound() : Ok(workout);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Workout workout)
        {
            _service.Add(workout);
            return CreatedAtAction(nameof(GetById), new { id = workout.Id }, workout);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return _service.Delete(id) ? NoContent() : NotFound();
        }
    }
}