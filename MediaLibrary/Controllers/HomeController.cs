using System.Diagnostics;
using MediaLibrary.Filters;
using MediaLibrary.Models;
using MediaLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediaLibrary.Controllers
{
    [ServiceFilter(typeof(AuditLogActionFilter))]
    public class HomeController : Controller
    {
        private readonly MediaService _mediaService;

        public HomeController(MediaService mediaService)
        {
            _mediaService = mediaService;
        }

        public IActionResult Index(string? search, string? category, string? sortBy, bool clearSession = false)
        {
            if (clearSession)
            {
                HttpContext.Session.Remove("LastSearch");
                HttpContext.Session.Remove("LastCategory");
                HttpContext.Session.Remove("LastSort");
            }
            else if (search == null && category == null && sortBy == null)
            {
                search = HttpContext.Session.GetString("LastSearch");
                category = HttpContext.Session.GetString("LastCategory");
                sortBy = HttpContext.Session.GetString("LastSort");
            }
            else
            {
                HttpContext.Session.SetString("LastSearch", search ?? "");
                HttpContext.Session.SetString("LastCategory", category ?? "All");
                HttpContext.Session.SetString("LastSort", sortBy ?? "title");
            }

            int visits = (HttpContext.Session.GetInt32("CatalogVisits") ?? 0) + 1;
            HttpContext.Session.SetInt32("CatalogVisits", visits);

            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCategory = category ?? "All";
            ViewBag.CurrentSort = sortBy ?? "title";
            ViewBag.CatalogVisits = visits;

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
            if (User.Identity?.IsAuthenticated == true && string.IsNullOrWhiteSpace(review.ReviewerName))
            {
                review.ReviewerName = User.Identity.Name ?? "Member";
            }

            if (ModelState.IsValid)
            {
                _mediaService.AddReview(review);
                TempData["StatusMessage"] = "Thank you! Your review has been posted.";
                return RedirectToAction(nameof(Details), new { id = review.MediaItemId });
            }

            var item = _mediaService.GetById(review.MediaItemId);
            if (item == null) return NotFound();
            return View("Details", item);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("Home/StatusCode/{code:int}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult StatusCodePage(int code)
        {
            ViewBag.StatusCode = code;
            return View("StatusCode");
        }
    }
}
