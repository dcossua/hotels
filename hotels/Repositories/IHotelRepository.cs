using hotels.Models;

namespace hotels.Repositories
{
    /// <summary>
    /// Defines the methods to obtain hotel data.
    /// </summary>
    public interface IHotelRepository
    {
        /// <summary>
        /// Gets the hotels that match the filter.
        /// </summary>
        /// <param name="filter">The search criteria. Empty criteria are ignored.</param>
        /// <returns>A list of <see cref="Hotel"/></returns>
        List<Hotel> GetHotels(HotelFilter filter);

        /// <summary>
        /// Gets a hotel by its id.
        /// </summary>
        /// <param name="id">The hotel id.</param>
        /// <returns>The <see cref="Hotel"/>, or <c>null</c> if there is no hotel with that id.</returns>
        Hotel? GetHotelById(int id);

        /// <summary>
        /// Saves a new hotel.
        /// </summary>
        /// <param name="hotel">The hotel to save.</param>
        /// <returns>The saved <see cref="Hotel"/>, with the ids the database gave it.</returns>
        Hotel Add(Hotel hotel);

        /// <summary>
        /// Replaces the data of an existing hotel, rooms included.
        /// </summary>
        /// <param name="id">The id of the hotel to update.</param>
        /// <param name="hotel">The new data.</param>
        /// <returns>The updated <see cref="Hotel"/>, or <c>null</c> if there is no hotel with that id.</returns>
        Hotel? Update(int id, Hotel hotel);

        /// <summary>
        /// Deletes a hotel and its rooms.
        /// </summary>
        /// <param name="id">The id of the hotel to delete.</param>
        /// <returns><c>true</c> if it was deleted, <c>false</c> if there is no hotel with that id.</returns>
        bool Delete(int id);
    }
}
