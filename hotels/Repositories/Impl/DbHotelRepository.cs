using hotels.Data;
using hotels.Models;
using Microsoft.EntityFrameworkCore;

namespace hotels.Repositories.Impl
{
    /// <summary>
    /// Implements <see cref="IHotelRepository"/> reading hotels from the database.
    /// </summary>
    public class DbHotelRepository : IHotelRepository
    {
        private readonly HotelsDbContext _db;

        public DbHotelRepository(HotelsDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Gets all hotels.
        /// </summary>
        /// <returns>A list of <see cref="Hotel"/></returns>
        public List<Hotel> GetHotels()
        {
            // Include: also load each hotel's rooms (they live in another table)
            // AsNoTracking: we only read, so EF doesn't need to watch for changes
            return _db.Hotels.Include(h => h.Rooms).AsNoTracking().ToList();
        }

        /// <summary>
        /// Gets a hotel by its id.
        /// </summary>
        /// <param name="id">The hotel id.</param>
        /// <returns>The <see cref="Hotel"/>, or <c>null</c> if there is no hotel with that id.</returns>
        public Hotel? GetHotelById(int id)
        {
            return _db.Hotels.Include(h => h.Rooms).AsNoTracking().FirstOrDefault(hotel => hotel.Id == id);
        }
    }
}