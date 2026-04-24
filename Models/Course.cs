namespace OnlineCourse.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? ImagePath { get; set; }
        public string Instructor { get; set; } = string.Empty;
        public string? Duration { get; set; }       // e.g. "8 hours"
        public decimal Price { get; set; }          // 0 = Free
        public bool IsFeatured { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int CategoryId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public Category Category { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}