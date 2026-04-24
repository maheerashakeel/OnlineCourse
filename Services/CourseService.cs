using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.Models;

namespace OnlineCourse.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        // Dependency Injection — DbContext and WebHostEnvironment
        public CourseService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<List<Course>> GetAllAsync(bool activeOnly = true)
        {
            var query = _context.Courses.Include(c => c.Category).AsQueryable();
            if (activeOnly) query = query.Where(c => c.IsActive);
            return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<List<Course>> GetFeaturedAsync()
        {
            return await _context.Courses
                .Include(c => c.Category)
                .Where(c => c.IsFeatured && c.IsActive)
                .Take(6)
                .ToListAsync();
        }

        public async Task<List<Course>> SearchAsync(string? query, int? categoryId)
        {
            var courses = _context.Courses
                .Include(c => c.Category)
                .Where(c => c.IsActive);

            if (!string.IsNullOrEmpty(query))
                courses = courses.Where(c =>
                    c.Title.Contains(query) ||
                    c.Description.Contains(query) ||
                    c.Instructor.Contains(query));

            if (categoryId.HasValue && categoryId > 0)
                courses = courses.Where(c => c.CategoryId == categoryId);

            return await courses.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Course> CreateAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<Course> UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }

        // Upload image to wwwroot/images/courses/
        public async Task<string?> SaveImageAsync(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0) return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "courses");
            Directory.CreateDirectory(uploadsFolder);

            // Generate unique file name
            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/images/courses/{uniqueName}";
        }
    }
}