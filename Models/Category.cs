namespace OnlineCourse.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; }  // Bootstrap icon class, e.g. "bi-code-slash"

        // Navigation
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}