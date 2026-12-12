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
            repository.Setup(r => r.GetHotels()).Returns(_hotels);

            _controller = new HotelsController(repository.Object);
        }

        [Fact]
        public void GetAllHotels_ReturnsOkWithAllHotels()
        {
            // Act
            var result = _controller.GetAllHotels();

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
        public void GetHotelDetail_NullId_ReturnsNotFound()
        {
            // Act
            var result = _controller.GetHotelDetail(null);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}