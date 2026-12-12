using hotels.Models;
using Microsoft.EntityFrameworkCore;

namespace hotels.Data
{
    /// <summary>
    /// Entry point to the hotels database. Each DbSet is a table.
    /// </summary>
    public class HotelsDbContext : DbContext
    {
        public HotelsDbContext(DbContextOptions<HotelsDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// The Hotels table.
        /// </summary>
        public DbSet<Hotel> Hotels => Set<Hotel>();

        /// <summary>
        /// The Rooms table.
        /// </summary>
        public DbSet<Room> Rooms => Set<Room>();

        /// <summary>
        /// Tells EF Core how to map our classes to tables.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Hotel>(hotel =>
            {
                // Save the enum as text ("AllInclusive") instead of a number (0)
                hotel.Property(h => h.BoardBasis).HasConversion<string>();

                // A hotel has many rooms; each room points to its hotel with HotelId
                hotel.HasMany(h => h.Rooms)
                     .WithOne()
                     .HasForeignKey(r => r.HotelId);
            });

            modelBuilder.Entity<Room>(room =>
            {
                room.Property(r => r.RoomType).HasConversion<string>();
            });
        }
    }
}