using Microsoft.AspNetCore.Mvc;
using hotels.Models;
using hotels.Resources;
using hotels.Repositories;

namespace hotels.Controllers
{
    [ApiController]
    [Produces("application/json")]
    [Route("api/hotels")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelRepository _repository;

        public HotelsController(IHotelRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Get all hotels, optionally filtered.
        /// </summary>
        /// <param name="filter">Optional search criteria, from the query string.</param>
        /// <returns>A list of hotels</returns>
        // GET: /api/hotels?location=maldives&minRating=4.5&boardBasis=AllInclusive
        [HttpGet]
        public ActionResult<IEnumerable<Hotel>> GetAllHotels([FromQuery] HotelFilter filter) => Ok(_repository.GetHotels(filter));
        
        /// <summary>
        /// Get the details of a hotel.
        /// </summary>
        /// <param name="id">Hotel ID</param>
        /// <returns>The specified hotel or an error message if it was not found</returns>
        // GET: /api/hotels/{id}
        [HttpGet("{id:int}")]
        public ActionResult<Hotel> GetHotelDetail(int id)
        {

            // Get the hotel by ID
            var hotel = _repository.GetHotelById(id);

            // Check if the hotel is null
            if (hotel == null)
            {
                return NotFound(Messages.GetMessage("Error_HotelNotFound"));
            }

            // Return the hotel
            return Ok(hotel);
        }

        /// <summary>
        /// Create a new hotel.
        /// </summary>
        /// <param name="request">The hotel data.</param>
        /// <returns>The created hotel, with its new id</returns>
        // POST: /api/hotels
        [HttpPost]
        public ActionResult<Hotel> CreateHotel(HotelRequest request)
        {
            var hotel = _repository.Add(request.ToHotel());

            // 201 Created, with a "Location" header pointing to /api/hotels/{id}
            return CreatedAtAction(nameof(GetHotelDetail), new { id = hotel.Id }, hotel);
        }

        /// <summary>
        /// Update an existing hotel.
        /// </summary>
        /// <param name="id">Hotel ID</param>
        /// <param name="request">The new hotel data.</param>
        /// <returns>The updated hotel or an error message if it was not found</returns>
        // PUT: /api/hotels/{id}
        [HttpPut("{id:int}")]
        public ActionResult<Hotel> UpdateHotel(int id, HotelRequest request)
        {
            var hotel = _repository.Update(id, request.ToHotel());

            if (hotel == null)
            {
                return NotFound(Messages.GetMessage("Error_HotelNotFound"));
            }

            return Ok(hotel);
        }

        /// <summary>
        /// Delete a hotel.
        /// </summary>
        /// <param name="id">Hotel ID</param>
        /// <returns>Nothing, or an error message if it was not found</returns>
        // DELETE: /api/hotels/{id}
        [HttpDelete("{id:int}")]
        public IActionResult DeleteHotel(int id)
        {
            if (!_repository.Delete(id))
            {
                return NotFound(Messages.GetMessage("Error_HotelNotFound"));
            }

            // 204 No Content: it worked and there is nothing to return
            return NoContent();
        }
    }
}
