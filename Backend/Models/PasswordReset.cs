using System;

namespace WorkoutREST.Models
{
    public class PasswordReset
    {
        public int Id { get; set; }

        public string Email { get; set; } = null!;

        public string Code { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }
    }
}
