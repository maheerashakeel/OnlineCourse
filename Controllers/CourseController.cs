using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.Models;
using OnlineCourse.Services;

namespace OnlineCourse.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CourseController(
            ICourseService courseService,
            IEnrollmentService enrollmentService,
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
            _context = context;
            _userManager = userManager;
        }

        // GET: /Course — All courses with search & filter
        [HttpGet]
        public async Task<IActionResult> Index(string? search, int? categoryId)
        {
            var courses = await _courseService.SearchAsync(search, categoryId);
            var categories = await _context.Categories.ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.Search = search;
            ViewBag.SelectedCategory = categoryId;
            return View(courses);
        }

        // GET: /Course/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();

            // Check if logged-in user is already enrolled
            bool isEnrolled = false;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User)!;
                isEnrolled = await _enrollmentService.IsEnrolledAsync(userId, id);
            }

            ViewBag.IsEnrolled = isEnrolled;
            ViewBag.EnrollmentCount = await _enrollmentService.GetCourseEnrollmentCountAsync(id);

            return View(course);
        }
    }
}
