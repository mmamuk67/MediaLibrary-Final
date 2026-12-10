using MediaLibrary.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediaLibrary.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync();
            }
            else
            {
                await context.Database.EnsureCreatedAsync();
            }

            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@medialibrary.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin#2026!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            var userEmail = "user@medialibrary.com";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var standardUser = new IdentityUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(standardUser, "User#2026!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(standardUser, "User");
                }
            }

            if (!await context.MediaItems.AnyAsync())
            {
                var seedItems = new List<MediaItem>
                {
                    new MediaItem
                    {
                        Title = "Inception",
                        Category = "Movie",
                        Creator = "Christopher Nolan",
                        ReleaseDate = new DateTime(2010, 7, 16),
                        Description = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                        ImageUrl = "https://images.unsplash.com/photo-1536440136628-849c177e76a1?auto=format&fit=crop&w=400&q=80",
                        Reviews = new List<Review>
                        {
                            new Review { ReviewerName = "Alex M.", Rating = 5, Comment = "Mind-bending plot and incredible Hans Zimmer score.", CreatedAt = DateTime.UtcNow.AddDays(-10) },
                            new Review { ReviewerName = "Jordan K.", Rating = 4, Comment = "Requires full attention, great visuals.", CreatedAt = DateTime.UtcNow.AddDays(-5) }
                        }
                    },
                    new MediaItem
                    {
                        Title = "Random Access Memories",
                        Category = "Music",
                        Creator = "Daft Punk",
                        ReleaseDate = new DateTime(2013, 5, 17),
                        Description = "The fourth studio album by French electronic duo Daft Punk, paying tribute to late 1970s and early 1980s American disco and funk.",
                        ImageUrl = "https://images.unsplash.com/photo-1511671782779-c97d3d27a1d4?auto=format&fit=crop&w=400&q=80",
                        Reviews = new List<Review>
                        {
                            new Review { ReviewerName = "Sam T.", Rating = 5, Comment = "Flawless production from start to finish.", CreatedAt = DateTime.UtcNow.AddDays(-8) }
                        }
                    },
                    new MediaItem
                    {
                        Title = "The Legend of Zelda: Breath of the Wild",
                        Category = "Video Game",
                        Creator = "Nintendo EPD",
                        ReleaseDate = new DateTime(2017, 3, 3),
                        Description = "An open-world action-adventure game set in Hyrule where players explore, solve shrines, and defeat Calamity Ganon.",
                        ImageUrl = "https://images.unsplash.com/photo-1550745165-9bc0b252726f?auto=format&fit=crop&w=400&q=80",
                        Reviews = new List<Review>
                        {
                            new Review { ReviewerName = "Taylor R.", Rating = 5, Comment = "Redefined open-world exploration.", CreatedAt = DateTime.UtcNow.AddDays(-2) }
                        }
                    },
                    new MediaItem
                    {
                        Title = "Interstellar",
                        Category = "Movie",
                        Creator = "Christopher Nolan",
                        ReleaseDate = new DateTime(2014, 11, 7),
                        Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                        ImageUrl = "https://images.unsplash.com/photo-1446776811953-b23d57bd21aa?auto=format&fit=crop&w=400&q=80"
                    },
                    new MediaItem
                    {
                        Title = "Abbey Road",
                        Category = "Music",
                        Creator = "The Beatles",
                        ReleaseDate = new DateTime(1969, 9, 26),
                        Description = "The eleventh studio album by the English rock band The Beatles, featuring iconic tracks like Come Together and Here Comes the Sun.",
                        ImageUrl = "https://images.unsplash.com/photo-1487180144351-b8472da7d491?auto=format&fit=crop&w=400&q=80"
                    },
                    new MediaItem
                    {
                        Title = "Elden Ring",
                        Category = "Video Game",
                        Creator = "FromSoftware",
                        ReleaseDate = new DateTime(2022, 2, 25),
                        Description = "An action role-playing game set in the Lands Between, crafted by Hidetaka Miyazaki and George R. R. Martin.",
                        ImageUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?auto=format&fit=crop&w=400&q=80"
                    }
                };

                context.MediaItems.AddRange(seedItems);
                await context.SaveChangesAsync();
            }
        }
    }
}
