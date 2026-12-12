using System.ComponentModel.DataAnnotations;
using hotels.Enums;

namespace hotels.Models
{
    /// <summary>
    /// Optional search criteria for hotels. Every criterion left empty is ignored.
    /// </summary>
    public class HotelFilter
    {
        /// <summary>
        /// Only hotels whose location contains this text (upper/lower case doesn't matter).
        /// </summary>
        public string? Location { get; set; }

        /// <summary>
        /// Only hotels with at least this rating.
        /// </summary>
        [Range(0, 5)]
        public float? MinRating { get; set; }

        /// <summary>
        /// Only hotels with this board basis.
        /// </summary>
        public EBoardBasis? BoardBasis { get; set; }
    }
}