using System.ComponentModel.DataAnnotations;
using hotels.Enums;

namespace hotels.Models
{
    /// <summary>
    /// The data a client sends to create or update a room.
    /// </summary>
    public class RoomRequest
    {
        /// <summary>
        /// Get or set the room type.
        /// </summary>
        public ERoomType RoomType { get; set; }

        /// <summary>
        /// Get or set the amount of rooms of this type.
        /// </summary>
        [Range(1, 1000)]
        public int Amount { get; set; }
    }
}