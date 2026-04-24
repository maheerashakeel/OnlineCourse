using Microsoft.AspNetCore.Identity;

namespace OnlineCourse.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; } = DateTime.Now;
        public string? ProfilePicture { get; set; }

        // Navigation
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}