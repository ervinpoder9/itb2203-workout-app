using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Lisa teenused
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();
app.MapControllers();

// Lisa Scalar UI
app.MapScalarApiReference(options =>
{
    options.Title = "Workout API";
    options.Theme = ScalarTheme.Default; 
});

app.Run();