using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;

[ApiController]
[Route("api/[controller]")]
public class WorkoutController : ControllerBase
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("profile")]
    public IActionResult Profile()
    {
        return Ok(new { message = $"Hello {User.Identity?.Name}" });
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("workouts")]
    public IActionResult GetWorkouts()
    {
        var workouts = new[]
        {
            new { Id = 1, Name = "Push-ups" },
            new { Id = 2, Name = "Squats" }
        };
        return Ok(workouts);
    }
}