using Microsoft.AspNetCore.Mvc;
using Practical7_CourseFeedback.Models;

namespace Practical7_CourseFeedback.Controllers
{
    public class FeedbackController : Controller
    {
        private static readonly List<CourseFeedback> Store = new();
        private static int _nextId = 1;

        public IActionResult Index()
        {
            ViewBag.Entries = Store;
            return View(new CourseFeedback());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CourseFeedback model)
        {
            if (ModelState.IsValid)
            {
                model.Id = _nextId++;
                Store.Add(model);
                TempData["Message"] = "Thank you! Your feedback was submitted.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Entries = Store;
            return View(model);   // redisplay form with validation messages
        }
    }
}
