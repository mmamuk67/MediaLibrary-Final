using MediaLibrary.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaLibrary.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MediaItem> MediaItems => Set<MediaItem>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MediaItem>()
                .HasMany(m => m.Reviews)
                .WithOne()
                .HasForeignKey(r => r.MediaItemId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
