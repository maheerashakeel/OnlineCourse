namespace OnlineCourse.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.Now;
        public bool IsCompleted { get; set; } = false;

        // Navigation Properties
        public ApplicationUser User { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }
}