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
        public void GetAll_SortsByAllSupportedModes()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            var byDateDesc = service.GetAll(null, "All", "date_desc");
            Assert.Equal("Elden Ring", byDateDesc[0].Title);
            Assert.Equal("Inception", byDateDesc[2].Title);

            var byDateAsc = service.GetAll(null, null, "date_asc");
            Assert.Equal("Inception", byDateAsc[0].Title);
            Assert.Equal("Elden Ring", byDateAsc[2].Title);

            var byRating = service.GetAll(null, null, "rating");
            Assert.Equal("Inception", byRating[0].Title);

            var byCategory = service.GetAll(null, null, "category");
            Assert.Equal("Movie", byCategory[0].Category);
            Assert.Equal("Music", byCategory[1].Category);
            Assert.Equal("Video Game", byCategory[2].Category);
        }

        [Fact]
        public void GetById_ReturnsNullWhenNotFound()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            Assert.Null(service.GetById(999));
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
        public void UpdateMedia_ModifiesExistingRecordAndHandlesFallbackAndMissingId()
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
                ImageUrl = ""
            };

            var result = service.UpdateMedia(updated);
            var fetched = service.GetById(2);

            Assert.True(result);
            Assert.Equal("Random Access Memories (10th Anniversary)", fetched!.Title);
            Assert.Contains("placeholder.com", fetched.ImageUrl);

            Assert.False(service.UpdateMedia(new MediaItem { Id = 999, Title = "Missing" }));
        }

        [Fact]
        public void DeleteMedia_RemovesItemOrReturnsFalseWhenMissing()
        {
            using var context = CreateInMemoryContext();
            var service = new MediaService(context);

            Assert.True(service.DeleteMedia(3));
            Assert.Null(service.GetById(3));
            Assert.False(service.DeleteMedia(999));
        }

        [Fact]
        public void AddReview_AddsReviewUpdatesRatingAndHandlesMissingItem()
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

            Assert.False(service.AddReview(new Review
            {
                MediaItemId = 999,
                ReviewerName = "Ghost",
                Rating = 5,
                Comment = "No media"
            }));
        }
    }
}
