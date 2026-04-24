using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.Services;

namespace OnlineCourse.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly AppDbContext _context;

        public HomeController(ICourseService courseService, AppDbContext context)
        {
            _courseService = courseService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Featured courses for home page
            var featured = await _courseService.GetFeaturedAsync();
            var categories = await _context.Categories.ToListAsync();

            ViewBag.Categories = categories;
            return View(featured);
        }
    }
}