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
        /// Gets the hotels that match the filter.
        /// </summary>
        /// <param name="filter">The search criteria. Empty criteria are ignored.</param>
        /// <returns>A list of <see cref="Hotel"/></returns>
        public List<Hotel> GetHotels(HotelFilter filter)
        {
            // Include: also load each hotel's rooms (they live in another table)
            // AsNoTracking: we only read, so EF doesn't need to watch for changes
            IQueryable<Hotel> query = _db.Hotels.Include(h => h.Rooms).AsNoTracking();

            // Nothing has been read from the database yet: each Where adds a condition
            // to the SQL query, and only the ToList() at the end runs it
            if (!string.IsNullOrWhiteSpace(filter.Location))
            {
                var location = filter.Location.ToLower();
                query = query.Where(h => h.Location.ToLower().Contains(location));
            }

            if (filter.MinRating != null)
            {
                query = query.Where(h => h.Rating >= filter.MinRating);
            }

            if (filter.BoardBasis != null)
            {
                query = query.Where(h => h.BoardBasis == filter.BoardBasis);
            }

            return query.OrderBy(h => h.Id).ToList();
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

        /// <summary>
        /// Saves a new hotel.
        /// </summary>
        /// <param name="hotel">The hotel to save.</param>
        /// <returns>The saved <see cref="Hotel"/>, with the ids the database gave it.</returns>
        public Hotel Add(Hotel hotel)
        {
            _db.Hotels.Add(hotel);
            _db.SaveChanges();
            return hotel;
        }

        /// <summary>
        /// Replaces the data of an existing hotel, rooms included.
        /// </summary>
        /// <param name="id">The id of the hotel to update.</param>
        /// <param name="hotel">The new data.</param>
        /// <returns>The updated <see cref="Hotel"/>, or <c>null</c> if there is no hotel with that id.</returns>
        public Hotel? Update(int id, Hotel hotel)
        {
            // Here we DO want tracking: EF watches the changes and saves them
            var existing = _db.Hotels.Include(h => h.Rooms).FirstOrDefault(h => h.Id == id);

            if (existing == null)
            {
                return null;
            }

            existing.Name = hotel.Name;
            existing.Location = hotel.Location;
            existing.Rating = hotel.Rating;
            existing.ImageUrl = hotel.ImageUrl;
            existing.DatesOfTravel = hotel.DatesOfTravel;
            existing.BoardBasis = hotel.BoardBasis;

            // Replace the rooms: EF deletes the old ones and inserts the new ones
            existing.Rooms.Clear();
            existing.Rooms.AddRange(hotel.Rooms);

            _db.SaveChanges();
            return existing;
        }

        /// <summary>
        /// Deletes a hotel and its rooms.
        /// </summary>
        /// <param name="id">The id of the hotel to delete.</param>
        /// <returns><c>true</c> if it was deleted, <c>false</c> if there is no hotel with that id.</returns>
        public bool Delete(int id)
        {
            var existing = _db.Hotels.Find(id);

            if (existing == null)
            {
                return false;
            }

            // The database deletes its rooms too (ON DELETE CASCADE)
            _db.Hotels.Remove(existing);
            _db.SaveChanges();
            return true;
        }
    }
}