using hotels.Enums;
using hotels.Repositories.Impl;

namespace hotels.Tests
{
    public class HotelRepositoryTests : IDisposable
    {
        // Each test gets its own temporary file, so tests never interfere with each other
        private readonly string _filePath = Path.Combine(Path.GetTempPath(), $"hotels-test-{Guid.NewGuid()}.json");

        // xUnit calls Dispose after every test: we clean up the temporary file
        public void Dispose()
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        [Fact]
        public void GetHotels_FileWithHotels_ReturnsAllHotels()
        {
            // Arrange
            File.WriteAllText(_filePath, """
                [
                  {
                    "id": 1,
                    "name": "Hotel 1",
                    "location": "Madrid",
                    "rating": 4.5,
                    "boardBasis": "AllInclusive",
                    "rooms": [ { "roomType": "DeluxeSuite", "amount": 5 } ]
                  },
                  { "id": 2, "name": "Hotel 2" }
                ]
                """);
            var repository = new HotelRepository(_filePath);

            // Act
            var hotels = repository.GetHotels();

            // Assert
            Assert.Equal(2, hotels.Count);

            var hotel = hotels[0];
            Assert.Equal(1, hotel.Id);
            Assert.Equal("Hotel 1", hotel.Name);
            Assert.Equal("Madrid", hotel.Location);
            Assert.Equal(4.5f, hotel.Rating);
            Assert.Equal(EBoardBasis.AllInclusive, hotel.BoardBasis);
            Assert.Single(hotel.Rooms);
            Assert.Equal(ERoomType.DeluxeSuite, hotel.Rooms[0].RoomType);
            Assert.Equal(5, hotel.Rooms[0].Amount);
        }

        [Fact]
        public void GetHotels_FileDoesNotExist_ReturnsEmptyList()
        {
            // Arrange: we never create the file
            var repository = new HotelRepository(_filePath);

            // Act
            var hotels = repository.GetHotels();

            // Assert
            Assert.Empty(hotels);
        }

        [Fact]
        public void GetHotels_EmptyArray_ReturnsEmptyList()
        {
            // Arrange
            File.WriteAllText(_filePath, "[]");
            var repository = new HotelRepository(_filePath);

            // Act
            var hotels = repository.GetHotels();

            // Assert
            Assert.Empty(hotels);
        }


        [Fact]
        public void GetHotelById_ExistingId_ReturnsThatHotel()
        {
            // Arrange
            File.WriteAllText(_filePath, """[ { "id": 1, "name": "Hotel 1" }, { "id": 2, "name": "Hotel 2" } ]""");
            var repository = new HotelRepository(_filePath);

            // Act
            var hotel = repository.GetHotelById(2);

            // Assert
            Assert.NotNull(hotel);
            Assert.Equal("Hotel 2", hotel.Name);
        }

        [Fact]
        public void GetHotelById_UnknownId_ReturnsNull()
        {
            // Arrange
            File.WriteAllText(_filePath, """[ { "id": 1, "name": "Hotel 1" } ]""");
            var repository = new HotelRepository(_filePath);

            // Act
            var hotel = repository.GetHotelById(99);

            // Assert
            Assert.Null(hotel);
        }
    }
}