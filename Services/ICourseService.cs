using OnlineCourse.Models;

namespace OnlineCourse.Services
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllAsync(bool activeOnly = true);
        Task<List<Course>> GetFeaturedAsync();
        Task<List<Course>> SearchAsync(string? query, int? categoryId);
        Task<Course?> GetByIdAsync(int id);
        Task<Course> CreateAsync(Course course);
        Task<Course> UpdateAsync(Course course);
        Task<bool> DeleteAsync(int id);
        Task<string?> SaveImageAsync(IFormFile imageFile);
    }
}