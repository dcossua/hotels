using System.Text.Json;
using System.Text.Json.Serialization;
using hotels.Models;

namespace hotels.Repositories.Impl
{
    /// <summary>
    /// Implements the methods from <see cref="IHotelRepository"/>.
    /// </summary>
    public class HotelRepository : IHotelRepository
    {
        /// <summary>
        /// How to read the JSON: ignore upper/lower case in property names and read enums as text.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly string _filePath;

        /// <summary>
        /// Creates a repository that reads hotels from the given JSON file.
        /// </summary>
        /// <param name="filePath">Path to the JSON file with the hotels.</param>
        public HotelRepository(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>
        /// Gets all hotels.
        /// </summary>
        /// <returns>A list of <see cref="Hotel"/></returns>
        public List<Hotel> GetHotels()
        {
            // If the file does not exists, we return an empty array
            if (!File.Exists(_filePath))
            {
                return new List<Hotel>();
            }

            // Read the file content
            var json = File.ReadAllText(_filePath);

            // Deserialize the JSON into a list of hotels
            return JsonSerializer.Deserialize<List<Hotel>>(json, JsonOptions) ?? new List<Hotel>();
        }

        /// <summary>
        /// Gets a hotel by its id.
        /// </summary>
        /// <param name="id">The hotel id.</param>
        /// <returns>The <see cref="Hotel"/>, or <c>null</c> if there is no hotel with that id.</returns>
        public Hotel? GetHotelById(int id)
        {
            return GetHotels().FirstOrDefault(hotel => hotel.Id == id);
        }
    }
}

