using MediaLibrary.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediaLibrary.Controllers
{
    public class MediaController : Controller
    {
        public IActionResult Index()
        {
            var media = new List<MediaItem>
            {
                new MediaItem
                {
                    Id = 1,
                    Title = "Minecraft",
                    Genre = "Sandbox",
                    MediaType = "Video Game",
                    ReleaseDate = new DateTime(2011, 11, 18),
                    Rating = 9.3
                },

                new MediaItem
                {
                    Id = 2,
                    Title = "Grand Theft Auto VI",
                    Genre = "Action Adventure",
                    MediaType = "Video Game",
                    ReleaseDate = new DateTime(2026, 11, 19),
                    Rating = 9.0 
                },

                new MediaItem
                {
                    Id = 3,
                    Title = "Jurassic Park",
                    Genre = "Adventure",
                    MediaType = "Movie",
                    ReleaseDate = new DateTime(1993, 6, 11),
                    Rating = 9.1
                },

                 new MediaItem
                {
                    Id = 4,
                    Title = "The Dark Knight",
                    Genre = "Action",
                    MediaType = "Movie",
                    ReleaseDate = new DateTime(2008, 7, 18),
                    Rating = 9.0
                },

                new MediaItem
                {
                    Id = 5,
                    Title = "Thriller",
                    Genre = "Pop",
                    MediaType = "Music",
                    ReleaseDate = new DateTime(1982, 11, 30),
                    Rating = 9.8
                },

                 new MediaItem
                {
                    Id = 6,
                    Title = "One of These Nights",
                    Genre = "Rock",
                    MediaType = "Music",
                    ReleaseDate = new DateTime(1975, 6, 10),
                    Rating = 7.5
                }
            };

            return View(media);
        }
    }
}
