using MediaLibrary.Models;
using MediaLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediaLibrary.Controllers.Api
{
    [ApiController]
    [Route("api/media")]
    public class MediaApiController : ControllerBase
    {
        private readonly MediaService _mediaService;

        public MediaApiController(MediaService mediaService)
        {
            _mediaService = mediaService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<MediaItem>> GetAll([FromQuery] string? search, [FromQuery] string? category, [FromQuery] string? sortBy)
        {
            var items = _mediaService.GetAll(search, category, sortBy);
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public ActionResult<MediaItem> GetById(int id)
        {
            var item = _mediaService.GetById(id);
            if (item == null) return NotFound(new { message = $"Media item {id} was not found." });
            return Ok(item);
        }

        [HttpPost]
        public ActionResult<MediaItem> Create([FromBody] MediaItem item)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            _mediaService.AddMedia(item);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] MediaItem item)
        {
            if (id != item.Id) return BadRequest(new { message = "Route ID does not match payload ID." });
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var updated = _mediaService.UpdateMedia(item);
            if (!updated) return NotFound(new { message = $"Media item {id} was not found." });

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var deleted = _mediaService.DeleteMedia(id);
            if (!deleted) return NotFound(new { message = $"Media item {id} was not found." });

            return NoContent();
        }

        [HttpPost("{id:int}/reviews")]
        public ActionResult<Review> AddReview(int id, [FromBody] Review review)
        {
            review.MediaItemId = id;
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var added = _mediaService.AddReview(review);
            if (!added) return NotFound(new { message = $"Media item {id} was not found." });

            return CreatedAtAction(nameof(GetById), new { id }, review);
        }
    }
}
