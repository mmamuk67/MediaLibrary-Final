using MediaLibrary.Data;
using MediaLibrary.Models;
using MediaLibrary.Services;
using Microsoft.EntityFrameworkCore;

namespace MediaLibrary.Tests
{
    public class MediaServiceTests
    {
        private static ApplicationDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);

            context.MediaItems.AddRange(
                new MediaItem
                {
                    Id = 1,
                    Title = "Inception",
                    Category = "Movie",
                    Creator = "Christopher Nolan",
                    ReleaseDate = new DateTime(2010, 7, 16),
                    Description = "Dream heist thriller.",
                    Reviews = new List<Review>
                    {
                        new Review { Id = 1, MediaItemId = 1, ReviewerName = "Alice", Rating = 5, Comment = "Amazing!" },
                        new Review { Id = 2, MediaItemId = 1, ReviewerName = "Bob", Rating = 4, Comment = "Great." }
                    }
                },
                new MediaItem
                {
                    Id = 2,
                    Title = "Random Access Memories",
                    Category = "Music",
                    Creator = "Daft Punk",
                    ReleaseDate = new DateTime(2013, 5, 17),
                    Description = "Electronic disco album."
                },
                new MediaItem
                {
                    Id = 3,
                    Title = "Elden Ring",
                    Category = "Video Game",
                    Creator = "FromSoftware",
                    ReleaseDate = new DateTime(2022, 2, 25),
                    Description = "Open-world action RPG."
                }
            );

            context.SaveChanges();
            return context;
        }

        [Fact]
        public void GetAll_FiltersByCategoryAndSearch()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            var movies = service.GetAll("Nolan", "Movie", "title");

            Assert.Single(movies);
            Assert.Equal("Inception", movies[0].Title);
        }

        [Fact]
        public void GetAll_SortsByDateDescending()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            var sorted = service.GetAll(null, "All", "date_desc");

            Assert.Equal(3, sorted.Count);
            Assert.Equal("Elden Ring", sorted[0].Title);
            Assert.Equal("Inception", sorted[2].Title);
        }

        [Fact]
        public void AddMedia_PersistsNewItemWithDefaultCoverWhenEmpty()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            var newItem = new MediaItem
            {
                Title = "Dune: Part Two",
                Category = "Movie",
                Creator = "Denis Villeneuve",
                ReleaseDate = new DateTime(2024, 3, 1),
                Description = "Sci-fi epic.",
                ImageUrl = ""
            };

            service.AddMedia(newItem);

            var saved = service.GetById(newItem.Id);
            Assert.NotNull(saved);
            Assert.Equal("Dune: Part Two", saved!.Title);
            Assert.Contains("placeholder.com", saved.ImageUrl);
        }

        [Fact]
        public void UpdateMedia_ModifiesExistingRecord()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            var updated = new MediaItem
            {
                Id = 2,
                Title = "Random Access Memories (10th Anniversary)",
                Category = "Music",
                Creator = "Daft Punk",
                ReleaseDate = new DateTime(2023, 5, 12),
                Description = "Expanded edition.",
                ImageUrl = "https://example.com/ram.jpg"
            };

            var result = service.UpdateMedia(updated);
            var fetched = service.GetById(2);

            Assert.True(result);
            Assert.Equal("Random Access Memories (10th Anniversary)", fetched!.Title);
        }

        [Fact]
        public void DeleteMedia_RemovesItemFromDatabase()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            var deleted = service.DeleteMedia(3);

            Assert.True(deleted);
            Assert.Null(service.GetById(3));
        }

        [Fact]
        public void AddReview_AddsReviewAndUpdatesAverageRating()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            var added = service.AddReview(new Review
            {
                MediaItemId = 1,
                ReviewerName = "Charlie",
                Rating = 3,
                Comment = "Solid movie."
            });

            var movie = service.GetById(1);
            Assert.True(added);
            Assert.Equal(3, movie!.Reviews.Count);
            Assert.Equal(4.0, movie.AverageRating);
        }
    }
}
