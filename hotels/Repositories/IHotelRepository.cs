using hotels.Models;

namespace hotels.Repositories
{
    /// <summary>
    /// Defines the methods to obtain hotel data.
    /// </summary>
    public interface IHotelRepository
    {
        /// <summary>
        /// Gets all hotels.
        /// </summary>
        /// <returns>A list of <see cref="Hotel"/></returns>
        List<Hotel> GetHotels();

        /// <summary>
        /// Gets a hotel by its id.
        /// </summary>
        /// <param name="id">The hotel id.</param>
        /// <returns>The <see cref="Hotel"/>, or <c>null</c> if there is no hotel with that id.</returns>
        Hotel? GetHotelById(int id);
    }
}
