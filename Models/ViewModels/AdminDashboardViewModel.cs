namespace OnlineCourse.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalCourses { get; set; }
        public int TotalUsers { get; set; }
        public int TotalEnrollments { get; set; }
        public int UnreadMessages { get; set; }
        public List<Course> RecentCourses { get; set; } = new();
        public List<Enrollment> RecentEnrollments { get; set; } = new();
    }
}