using hotels.Repositories.Impl;

namespace hotels.Data
{
    /// <summary>
    /// Creates the database and fills it with the initial hotels the first time.
    /// </summary>
    public static class DatabaseSeeder
    {
        /// <summary>
        /// Creates the database if it doesn't exist and, if it's empty,
        /// loads the hotels from the JSON file.
        /// </summary>
        /// <param name="db">The database.</param>
        /// <param name="jsonFilePath">Path to the JSON file with the initial hotels.</param>
        public static void Seed(HotelsDbContext db, string jsonFilePath)
        {
            db.Database.EnsureCreated();

            if (db.Hotels.Any())
            {
                return;
            }

            // We reuse the JSON repository to read the file
            var hotels = new HotelRepository(jsonFilePath).GetHotels();
            db.Hotels.AddRange(hotels);
            db.SaveChanges();
        }
    }
}