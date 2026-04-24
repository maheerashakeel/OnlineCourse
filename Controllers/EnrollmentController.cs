using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Data;
using OnlineCourse.Models;
using OnlineCourse.Services;

namespace OnlineCourse.Controllers
{
    [Authorize]  // Login required
    public class EnrollmentController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;  // Added for database access

        public EnrollmentController(
            IEnrollmentService enrollmentService,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)  // Added AppDbContext parameter
        {
            _enrollmentService = enrollmentService;
            _userManager = userManager;
            _context = context;  // Initialize _context
        }

        // GET: /Enrollment/MyCourses
        [HttpGet]
        public async Task<IActionResult> MyCourses()
        {
            var userId = _userManager.GetUserId(User)!;
            var enrollments = await _enrollmentService.GetUserEnrollmentsAsync(userId);
            return View(enrollments);
        }

        // POST: /Enrollment/Enroll
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = _userManager.GetUserId(User)!;

            // Check if course exists and get its price
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                TempData["Error"] = "Course not found.";
                return RedirectToAction("Index", "Course");
            }

            // If course has price > 0, redirect to payment page
            if (course.Price > 0)
            {
                TempData["Info"] = $"Please complete payment of Rs. {course.Price} to enroll.";
                return RedirectToAction("Payment", "Enrollment", new { courseId = courseId });
            }

            // Free course - direct enroll
            var success = await _enrollmentService.EnrollAsync(userId, courseId);

            if (success)
                TempData["Success"] = "Successfully enrolled in the course!";
            else
                TempData["Error"] = "You are already enrolled in this course.";

            return RedirectToAction("Details", "Course", new { id = courseId });
        }

        // GET: /Enrollment/Payment
        [HttpGet]
        public async Task<IActionResult> Payment(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                return RedirectToAction("Index", "Course");

            ViewBag.CourseId = courseId;
            ViewBag.CourseTitle = course.Title;
            ViewBag.Amount = course.Price;
            return View();
        }

        // POST: /Enrollment/ProcessPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int courseId)
        {
            var userId = _userManager.GetUserId(User)!;

            // TODO: In production, integrate with JazzCash, Easypaisa, or Stripe here
            // For now, simulate successful payment
            bool paymentSuccess = true;

            if (paymentSuccess)
            {
                var success = await _enrollmentService.EnrollAsync(userId, courseId);
                if (success)
                {
                    TempData["Success"] = "Payment successful! You are now enrolled.";
                }
                else
                {
                    TempData["Error"] = "You are already enrolled in this course.";
                }
            }
            else
            {
                TempData["Error"] = "Payment failed. Please try again.";
            }

            return RedirectToAction("Details", "Course", new { id = courseId });
        }

        // POST: /Enrollment/Unenroll
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unenroll(int courseId)
        {
            var userId = _userManager.GetUserId(User)!;
            await _enrollmentService.UnenrollAsync(userId, courseId);
            TempData["Success"] = "Successfully unenrolled from the course.";
            return RedirectToAction("MyCourses");
        }

        // AJAX endpoint — Returns JSON (Only for free courses)
        [HttpPost]
        public async Task<IActionResult> EnrollAjax(int courseId)
        {
            var userId = _userManager.GetUserId(User)!;

            // Check if course is free
            var course = await _context.Courses.FindAsync(courseId);
            if (course != null && course.Price > 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Please complete payment first."
                });
            }

            var success = await _enrollmentService.EnrollAsync(userId, courseId);

            return Json(new
            {
                success = success,
                message = success
                    ? "Successfully enrolled!"
                    : "You are already enrolled."
            });
        }
    }
}