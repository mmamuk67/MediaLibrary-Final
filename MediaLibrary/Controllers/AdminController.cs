using MediaLibrary.Filters;
using MediaLibrary.Models;
using MediaLibrary.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLibrary.Controllers
{
    [Authorize(Roles = "Admin")]
    [ServiceFilter(typeof(AuditLogActionFilter))]
    public class AdminController : Controller
    {
        private readonly MediaService _mediaService;

        public AdminController(MediaService mediaService)
        {
            _mediaService = mediaService;
        }

        public IActionResult Index()
        {
            var items = _mediaService.GetAll(null, null, "title");
            return View(items);
        }

        public IActionResult Create()
        {
            return View(new MediaItem { ReleaseDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MediaItem item)
        {
            if (ModelState.IsValid)
            {
                _mediaService.AddMedia(item);
                TempData["StatusMessage"] = $"Added \"{item.Title}\" to the catalog.";
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        public IActionResult Edit(int id)
        {
            var item = _mediaService.GetById(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MediaItem item)
        {
            if (ModelState.IsValid)
            {
                _mediaService.UpdateMedia(item);
                TempData["StatusMessage"] = $"Updated \"{item.Title}\".";
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _mediaService.DeleteMedia(id);
            TempData["StatusMessage"] = "Media item deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
