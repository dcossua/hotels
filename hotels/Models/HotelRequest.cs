using System.ComponentModel.DataAnnotations;
using hotels.Enums;

namespace hotels.Models
{
    /// <summary>
    /// The data a client sends to create or update a hotel.
    /// It has no ids: the database decides them.
    /// </summary>
    public class HotelRequest
    {
        /// <summary>
        /// Get or set the hotel name.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Get or set the hotel location.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Get or set the hotel rating, from 0 to 5.
        /// </summary>
        [Range(0, 5)]
        public float Rating { get; set; }

        /// <summary>
        /// Get or set the hotel image URL.
        /// </summary>
        [Url]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Get or set the hotel dates of travel.
        /// </summary>
        public List<string> DatesOfTravel { get; set; } = new();

        /// <summary>
        /// Get or set the hotel board basis.
        /// </summary>
        public EBoardBasis BoardBasis { get; set; }

        /// <summary>
        /// Get or set the hotel rooms.
        /// </summary>
        public List<RoomRequest> Rooms { get; set; } = new();

        /// <summary>
        /// Converts the request into a <see cref="Hotel"/>.
        /// </summary>
        /// <returns>A new <see cref="Hotel"/> with this data.</returns>
        public Hotel ToHotel()
        {
            return new Hotel
            {
                Name = Name,
                Location = Location,
                Rating = Rating,
                ImageUrl = ImageUrl ?? string.Empty,
                DatesOfTravel = DatesOfTravel,
                BoardBasis = BoardBasis,
                Rooms = Rooms
                    .Select(room => new Room { RoomType = room.RoomType, Amount = room.Amount })
                    .ToList()
            };
        }
    }
}