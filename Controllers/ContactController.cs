using Microsoft.AspNetCore.Mvc;
using OnlineCourse.Data;
using OnlineCourse.Models;

namespace OnlineCourse.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Contact model)
        {
            if (!ModelState.IsValid) return View(model);

            _context.Contacts.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your message has been sent. We will reply soon!";
            return RedirectToAction("Index");
        }
    }
}
