using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.Models;
using OnlineCourse.Models.ViewModels;
using OnlineCourse.Services;

namespace OnlineCourse.Controllers
{
    [Authorize(Roles = "Admin")]  // Admin only
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            AppDbContext context,
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _userManager = userManager;
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalCourses = await _context.Courses.CountAsync(),
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalEnrollments = await _context.Enrollments.CountAsync(),
                UnreadMessages = await _context.Contacts.CountAsync(c => !c.IsRead),
                RecentCourses = await _context.Courses
                    .Include(c => c.Category)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(5)
                    .ToListAsync(),
                RecentEnrollments = await _context.Enrollments
                    .Include(e => e.User)
                    .Include(e => e.Course)
                    .OrderByDescending(e => e.EnrolledAt)
                    .Take(10)
                    .ToListAsync()
            };
            return View(model);
        }

        // GET: /Admin/Courses
        public async Task<IActionResult> Courses()
        {
            var courses = await _courseService.GetAllAsync(activeOnly: false);
            return View(courses);
        }

        // GET: /Admin/CreateCourse
        [HttpGet]
        public async Task<IActionResult> CreateCourse()
        {
            var model = new CourseFormViewModel
            {
                Categories = await _context.Categories.ToListAsync()
            };
            return View("CourseForm", model);
        }

        // POST: /Admin/CreateCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(CourseFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _context.Categories.ToListAsync();
                return View("CourseForm", model);
            }

            // Upload image
            string? imagePath = null;
            if (model.ImageFile != null)
                imagePath = await _courseService.SaveImageAsync(model.ImageFile);

            var course = new Course
            {
                Title = model.Title,
                Description = model.Description,
                ShortDescription = model.ShortDescription,
                Instructor = model.Instructor,
                Duration = model.Duration,
                Price = model.Price,
                CategoryId = model.CategoryId,
                IsFeatured = model.IsFeatured,
                IsActive = model.IsActive,
                ImagePath = imagePath,
                CreatedAt = DateTime.Now
            };

            await _courseService.CreateAsync(course);
            TempData["Success"] = "Course created successfully!";
            return RedirectToAction("Courses");
        }

        // GET: /Admin/EditCourse/5
        [HttpGet]
        public async Task<IActionResult> EditCourse(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();

            var model = new CourseFormViewModel
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                ShortDescription = course.ShortDescription,
                Instructor = course.Instructor,
                Duration = course.Duration,
                Price = course.Price,
                CategoryId = course.CategoryId,
                IsFeatured = course.IsFeatured,
                IsActive = course.IsActive,
                ExistingImagePath = course.ImagePath,
                Categories = await _context.Categories.ToListAsync()
            };

            return View("CourseForm", model);
        }

        // POST: /Admin/EditCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(CourseFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _context.Categories.ToListAsync();
                return View("CourseForm", model);
            }

            var course = await _courseService.GetByIdAsync(model.Id);
            if (course == null) return NotFound();

            // Upload new image
            if (model.ImageFile != null)
                course.ImagePath = await _courseService.SaveImageAsync(model.ImageFile);

            course.Title = model.Title;
            course.Description = model.Description;
            course.ShortDescription = model.ShortDescription;
            course.Instructor = model.Instructor;
            course.Duration = model.Duration;
            course.Price = model.Price;
            course.CategoryId = model.CategoryId;
            course.IsFeatured = model.IsFeatured;
            course.IsActive = model.IsActive;

            await _courseService.UpdateAsync(course);
            TempData["Success"] = "Course updated successfully!";
            return RedirectToAction("Courses");
        }

        // POST: /Admin/DeleteCourse/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            await _courseService.DeleteAsync(id);
            TempData["Success"] = "Course deleted successfully.";
            return RedirectToAction("Courses");
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        // GET: /Admin/Enrollments
        public async Task<IActionResult> Enrollments()
        {
            var enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
            return View(enrollments);
        }

        // GET: /Admin/Messages
        public async Task<IActionResult> Messages()
        {
            var messages = await _context.Contacts
                .OrderByDescending(c => c.SentAt)
                .ToListAsync();
            return View(messages);
        }

        // POST: /Admin/MarkRead
        [HttpPost]
        public async Task<IActionResult> MarkRead(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                contact.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Messages");
        }
    }
}