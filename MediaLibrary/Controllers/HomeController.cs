using MediaLibrary.Models;
using MediaLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediaLibrary.Controllers
{
    public class HomeController : Controller
    {
        private readonly MediaService _mediaService;

        public HomeController(MediaService mediaService)
        {
            _mediaService = mediaService;
        }

        public IActionResult Index(string? search, string? category, string? sortBy)
        {
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCategory = category ?? "All";
            ViewBag.CurrentSort = sortBy ?? "title";

            var items = _mediaService.GetAll(search, category, sortBy);
            return View(items);
        }

        public IActionResult Details(int id)
        {
            var item = _mediaService.GetById(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddReview(Review review)
        {
            if (ModelState.IsValid)
            {
                _mediaService.AddReview(review);
                return RedirectToAction(nameof(Details), new { id = review.MediaItemId });
            }

            var item = _mediaService.GetById(review.MediaItemId);
            if (item == null) return NotFound();
            return View("Details", item);
        }
    }
}