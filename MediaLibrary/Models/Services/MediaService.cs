using MediaLibrary.Data;
using MediaLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace MediaLibrary.Services
{
    public class MediaService
    {
        private readonly ApplicationDbContext _context;

        public MediaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<MediaItem> GetAll(string? search, string? category, string? sortBy)
        {
            IQueryable<MediaItem> query = _context.MediaItems.Include(m => m.Reviews);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(m =>
                    m.Title.ToLower().Contains(term) ||
                    m.Creator.ToLower().Contains(term) ||
                    m.Description.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                string cat = category.Trim().ToLower();
                query = query.Where(m => m.Category.ToLower() == cat);
            }

            var items = query.ToList();

            IEnumerable<MediaItem> sorted = sortBy switch
            {
                "rating" => items.OrderByDescending(m => m.AverageRating),
                "date_desc" => items.OrderByDescending(m => m.ReleaseDate),
                "date_asc" => items.OrderBy(m => m.ReleaseDate),
                "category" => items.OrderBy(m => m.Category).ThenBy(m => m.Title),
                _ => items.OrderBy(m => m.Title)
            };

            return sorted.ToList();
        }

        public MediaItem? GetById(int id)
        {
            var item = _context.MediaItems
                .Include(m => m.Reviews)
                .FirstOrDefault(m => m.Id == id);

            if (item != null)
            {
                item.Reviews = item.Reviews.OrderByDescending(r => r.CreatedAt).ToList();
            }

            return item;
        }

        public void AddMedia(MediaItem item)
        {
            if (string.IsNullOrWhiteSpace(item.ImageUrl))
            {
                item.ImageUrl = "https://via.placeholder.com/300x400?text=Media+Cover";
            }

            _context.MediaItems.Add(item);
            _context.SaveChanges();
        }

        public bool UpdateMedia(MediaItem updated)
        {
            var existing = _context.MediaItems.FirstOrDefault(m => m.Id == updated.Id);
            if (existing == null) return false;

            existing.Title = updated.Title;
            existing.Category = updated.Category;
            existing.Creator = updated.Creator;
            existing.ReleaseDate = updated.ReleaseDate;
            existing.Description = updated.Description;
            existing.ImageUrl = string.IsNullOrWhiteSpace(updated.ImageUrl)
                ? "https://via.placeholder.com/300x400?text=Media+Cover"
                : updated.ImageUrl;

            _context.SaveChanges();
            return true;
        }

        public bool DeleteMedia(int id)
        {
            var item = _context.MediaItems.FirstOrDefault(m => m.Id == id);
            if (item == null) return false;

            _context.MediaItems.Remove(item);
            _context.SaveChanges();
            return true;
        }

        public bool AddReview(Review review)
        {
            var item = _context.MediaItems.FirstOrDefault(m => m.Id == review.MediaItemId);
            if (item == null) return false;

            review.CreatedAt = DateTime.UtcNow;
            _context.Reviews.Add(review);
            _context.SaveChanges();
            return true;
        }
    }
}
