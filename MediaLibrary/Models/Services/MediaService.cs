using MediaLibrary.Models;

namespace MediaLibrary.Services
{
    public class MediaService
    {
        private readonly List<MediaItem> _items;
        private int _nextMediaId = 7;
        private int _nextReviewId = 5;

        public MediaService()
        {
            _items = new List<MediaItem>
            {
                new MediaItem
                {
                    Id = 1,
                    Title = "Inception",
                    Category = "Movie",
                    Creator = "Christopher Nolan",
                    ReleaseDate = new DateTime(2010, 7, 16),
                    Description = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                    ImageUrl = "https://images.unsplash.com/photo-1536440136628-849c177e76a1?auto=format&fit=crop&w=400&q=80",
                    Reviews = new List<Review>
                    {
                        new Review { Id = 1, MediaItemId = 1, ReviewerName = "Alex M.", Rating = 5, Comment = "Mind-bending plot and incredible Hans Zimmer score.", CreatedAt = DateTime.Now.AddDays(-10) },
                        new Review { Id = 2, MediaItemId = 1, ReviewerName = "Jordan K.", Rating = 4, Comment = "Requires full attention, great visuals.", CreatedAt = DateTime.Now.AddDays(-5) }
                    }
                },
                new MediaItem
                {
                    Id = 2,
                    Title = "Random Access Memories",
                    Category = "Music",
                    Creator = "Daft Punk",
                    ReleaseDate = new DateTime(2013, 5, 17),
                    Description = "The fourth studio album by French electronic duo Daft Punk, paying tribute to late 1970s and early 1980s American disco and funk.",
                    ImageUrl = "https://images.unsplash.com/photo-1511671782779-c97d3d27a1d4?auto=format&fit=crop&w=400&q=80",
                    Reviews = new List<Review>
                    {
                        new Review { Id = 3, MediaItemId = 2, ReviewerName = "Sam T.", Rating = 5, Comment = "Flawless production from start to finish.", CreatedAt = DateTime.Now.AddDays(-8) }
                    }
                },
                new MediaItem
                {
                    Id = 3,
                    Title = "The Legend of Zelda: Breath of the Wild",
                    Category = "Video Game",
                    Creator = "Nintendo EPD",
                    ReleaseDate = new DateTime(2017, 3, 3),
                    Description = "An open-world action-adventure game set in Hyrule where players explore, solve shrines, and defeat Calamity Ganon.",
                    ImageUrl = "https://images.unsplash.com/photo-1550745165-9bc0b252726f?auto=format&fit=crop&w=400&q=80",
                    Reviews = new List<Review>
                    {
                        new Review { Id = 4, MediaItemId = 3, ReviewerName = "Taylor R.", Rating = 5, Comment = "Redefined open-world exploration.", CreatedAt = DateTime.Now.AddDays(-2) }
                    }
                },
                new MediaItem
                {
                    Id = 4,
                    Title = "Interstellar",
                    Category = "Movie",
                    Creator = "Christopher Nolan",
                    ReleaseDate = new DateTime(2014, 11, 7),
                    Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                    ImageUrl = "https://images.unsplash.com/photo-1446776811953-b23d57bd21aa?auto=format&fit=crop&w=400&q=80"
                },
                new MediaItem
                {
                    Id = 5,
                    Title = "Abbey Road",
                    Category = "Music",
                    Creator = "The Beatles",
                    ReleaseDate = new DateTime(1969, 9, 26),
                    Description = "The eleventh studio album by the English rock band The Beatles, featuring iconic tracks like Come Together and Here Comes the Sun.",
                    ImageUrl = "https://images.unsplash.com/photo-1487180144351-b8472da7d491?auto=format&fit=crop&w=400&q=80"
                },
                new MediaItem
                {
                    Id = 6,
                    Title = "Elden Ring",
                    Category = "Video Game",
                    Creator = "FromSoftware",
                    ReleaseDate = new DateTime(2022, 2, 25),
                    Description = "An action role-playing game set in the Lands Between, crafted by Hidetaka Miyazaki and George R. R. Martin.",
                    ImageUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?auto=format&fit=crop&w=400&q=80"
                }
            };
        }

        public List<MediaItem> GetAll(string? search, string? category, string? sortBy)
        {
            IEnumerable<MediaItem> query = _items;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m =>
                    m.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    m.Creator.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    m.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                query = query.Where(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            query = sortBy switch
            {
                "rating" => query.OrderByDescending(m => m.AverageRating),
                "date_desc" => query.OrderByDescending(m => m.ReleaseDate),
                "date_asc" => query.OrderBy(m => m.ReleaseDate),
                "category" => query.OrderBy(m => m.Category).ThenBy(m => m.Title),
                _ => query.OrderBy(m => m.Title)
            };

            return query.ToList();
        }

        public MediaItem? GetById(int id) => _items.FirstOrDefault(m => m.Id == id);

        public void AddMedia(MediaItem item)
        {
            item.Id = _nextMediaId++;
            if (string.IsNullOrWhiteSpace(item.ImageUrl))
            {
                item.ImageUrl = "https://via.placeholder.com/300x400?text=Media+Cover";
            }
            _items.Add(item);
        }

        public void UpdateMedia(MediaItem updated)
        {
            var existing = GetById(updated.Id);
            if (existing == null) return;

            existing.Title = updated.Title;
            existing.Category = updated.Category;
            existing.Creator = updated.Creator;
            existing.ReleaseDate = updated.ReleaseDate;
            existing.Description = updated.Description;
            existing.ImageUrl = string.IsNullOrWhiteSpace(updated.ImageUrl)
                ? "https://via.placeholder.com/300x400?text=Media+Cover"
                : updated.ImageUrl;
        }

        public void DeleteMedia(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public void AddReview(Review review)
        {
            var item = GetById(review.MediaItemId);
            if (item == null) return;

            review.Id = _nextReviewId++;
            review.CreatedAt = DateTime.Now;
            item.Reviews.Insert(0, review);
        }
    }
}