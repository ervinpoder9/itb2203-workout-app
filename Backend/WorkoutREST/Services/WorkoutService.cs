using WorkoutREST.Models;

namespace WorkoutREST.Services
{
    public class WorkoutService
    {
        private readonly List<Workout> _workouts = new()
        {
            new Workout { Id = 1, Name = "Push-ups", Duration = 10 },
            new Workout { Id = 2, Name = "Squats", Duration = 15 }
        };

        public IEnumerable<Workout> GetAll() => _workouts;
        public Workout? GetById(int id) => _workouts.FirstOrDefault(w => w.Id == id);
        public void Add(Workout workout) => _workouts.Add(workout);
        public bool Delete(int id)
        {
            var workout = GetById(id);
            if (workout == null) return false;
            _workouts.Remove(workout);
            return true;
        }
    }
}