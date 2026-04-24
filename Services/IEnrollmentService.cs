using OnlineCourse.Models;

namespace OnlineCourse.Services
{
    public interface IEnrollmentService
    {
        Task<bool> IsEnrolledAsync(string userId, int courseId);
        Task<bool> EnrollAsync(string userId, int courseId);
        Task<bool> UnenrollAsync(string userId, int courseId);
        Task<List<Enrollment>> GetUserEnrollmentsAsync(string userId);
        Task<List<Enrollment>> GetAllEnrollmentsAsync();
        Task<int> GetCourseEnrollmentCountAsync(int courseId);
    }
}