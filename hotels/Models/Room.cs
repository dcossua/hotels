using hotels.Enums;

namespace hotels.Models
{
    /// <summary>
    /// Represents a room in a hotel.
    /// </summary>
    public class Room
    {
        /// <summary>
        /// Get or set the room id.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Get or set the id of the hotel this room belongs to.
        /// </summary>
        public int HotelId { get; set; }
        /// <summary>
        /// Get or set the room type.
        /// </summary>
        public ERoomType RoomType { get; set; }
        /// <summary>
        /// Get or set the amount.
        /// </summary>
        public int Amount { get; set; }
    }
}
