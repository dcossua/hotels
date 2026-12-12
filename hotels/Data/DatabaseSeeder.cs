using System.Text.Json;
using System.Text.Json.Serialization;
using hotels.Models;

namespace hotels.Data
{
    /// <summary>
    /// Creates the database and fills it with the initial hotels the first time.
    /// </summary>
    public static class DatabaseSeeder
    {
        /// <summary>
        /// How to read the JSON: ignore upper/lower case in property names and read enums as text.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        /// <summary>
        /// Creates the database if it doesn't exist and, if it's empty,
        /// loads the hotels from the JSON file.
        /// </summary>
        /// <param name="db">The database.</param>
        /// <param name="jsonFilePath">Path to the JSON file with the initial hotels.</param>
        public static void Seed(HotelsDbContext db, string jsonFilePath)
        {
            db.Database.EnsureCreated();

            // Only the first time: if there are hotels already, or no file, there is nothing to do
            if (db.Hotels.Any() || !File.Exists(jsonFilePath))
            {
                return;
            }

            var json = File.ReadAllText(jsonFilePath);
            var hotels = JsonSerializer.Deserialize<List<Hotel>>(json, JsonOptions) ?? new List<Hotel>();

            db.Hotels.AddRange(hotels);
            db.SaveChanges();
        }
    }
}