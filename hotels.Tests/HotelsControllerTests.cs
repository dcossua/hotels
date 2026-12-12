using hotels.Controllers;
using hotels.Models;
using hotels.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace hotels.Tests
{
    public class HotelsControllerTests
    {
        private readonly List<Hotel> _hotels = new()
        {
            new Hotel { Id = 1, Name = "Hotel 1" },
            new Hotel { Id = 2, Name = "Hotel 2" }
        };

        private readonly HotelsController _controller;

        public HotelsControllerTests()
        {
            // The controller needs a repository. We give it a fake one (a mock)
            // so we test only the controller, without reading any file.
            var repository = new Mock<IHotelRepository>();
            repository.Setup(r => r.GetHotels(It.IsAny<HotelFilter>())).Returns(_hotels);
            repository.Setup(r => r.GetHotelById(It.IsAny<int>()))
                      .Returns((int id) => _hotels.FirstOrDefault(h => h.Id == id));

            // Add: pretend the database gives the new hotel the id 3
            repository.Setup(r => r.Add(It.IsAny<Hotel>()))
                      .Returns((Hotel hotel) => { hotel.Id = 3; return hotel; });

            // Update and Delete only work for hotel 1 (for any other id, a mock returns null / false)
            repository.Setup(r => r.Update(1, It.IsAny<Hotel>()))
                      .Returns((int id, Hotel hotel) => { hotel.Id = id; return hotel; });
            repository.Setup(r => r.Delete(1)).Returns(true);
            _controller = new HotelsController(repository.Object);
        }

        [Fact]
        public void GetAllHotels_ReturnsOkWithAllHotels()
        {
            // Act
            var result = _controller.GetAllHotels(new HotelFilter());

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(_hotels, ok.Value);
        }

        [Fact]
        public void GetHotelDetail_ExistingId_ReturnsOkWithThatHotel()
        {
            // Act
            var result = _controller.GetHotelDetail(2);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var hotel = Assert.IsType<Hotel>(ok.Value);
            Assert.Equal("Hotel 2", hotel.Name);
        }

        [Fact]
        public void GetHotelDetail_UnknownId_ReturnsNotFound()
        {
            // Act
            var result = _controller.GetHotelDetail(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public void CreateHotel_ReturnsCreatedWithNewHotel()
        {
            // Arrange
            var request = new HotelRequest { Name = "New hotel", Location = "Lisbon" };

            // Act
            var result = _controller.CreateHotel(request);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(HotelsController.GetHotelDetail), created.ActionName);
            var hotel = Assert.IsType<Hotel>(created.Value);
            Assert.Equal(3, hotel.Id);
            Assert.Equal("New hotel", hotel.Name);
        }

        [Fact]
        public void UpdateHotel_ExistingId_ReturnsOkWithUpdatedHotel()
        {
            // Arrange
            var request = new HotelRequest { Name = "Renamed", Location = "Madrid" };

            // Act
            var result = _controller.UpdateHotel(1, request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var hotel = Assert.IsType<Hotel>(ok.Value);
            Assert.Equal("Renamed", hotel.Name);
        }

        [Fact]
        public void UpdateHotel_UnknownId_ReturnsNotFound()
        {
            // Arrange
            var request = new HotelRequest { Name = "Renamed", Location = "Madrid" };

            // Act
            var result = _controller.UpdateHotel(99, request);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public void DeleteHotel_ExistingId_ReturnsNoContent()
        {
            // Act
            var result = _controller.DeleteHotel(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void DeleteHotel_UnknownId_ReturnsNotFound()
        {
            // Act
            var result = _controller.DeleteHotel(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}