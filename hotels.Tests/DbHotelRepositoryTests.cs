using hotels.Data;
using hotels.Enums;
using hotels.Models;
using hotels.Repositories.Impl;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace hotels.Tests
{
    public class DbHotelRepositoryTests : IDisposable
    {
        // An in-memory SQLite database: real SQL, but it lives only while the connection is open
        private readonly SqliteConnection _connection;
        private readonly HotelsDbContext _db;

        public DbHotelRepositoryTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<HotelsDbContext>()
                .UseSqlite(_connection)
                .Options;

            _db = new HotelsDbContext(options);
            _db.Database.EnsureCreated();

            _db.Hotels.AddRange(
                new Hotel
                {
                    Id = 1,
                    Name = "Hotel 1",
                    BoardBasis = EBoardBasis.AllInclusive,
                    DatesOfTravel = new List<string> { "2024-01-01", "2024-01-07" },
                    Rooms = new List<Room> { new Room { RoomType = ERoomType.DeluxeSuite, Amount = 5 } }
                },
                new Hotel { Id = 2, Name = "Hotel 2" });
            _db.SaveChanges();

            // Forget what we just saved, so the tests really read from the database
            _db.ChangeTracker.Clear();
        }

        public void Dispose()
        {
            _db.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public void GetHotels_ReturnsAllHotels()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var hotels = repository.GetHotels();

            // Assert
            Assert.Equal(2, hotels.Count);
        }

        [Fact]
        public void GetHotelById_ExistingId_ReturnsHotelWithRoomsAndDates()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var hotel = repository.GetHotelById(1);

            // Assert
            Assert.NotNull(hotel);
            Assert.Equal("Hotel 1", hotel.Name);
            Assert.Equal(EBoardBasis.AllInclusive, hotel.BoardBasis);
            Assert.Equal(new List<string> { "2024-01-01", "2024-01-07" }, hotel.DatesOfTravel);
            var room = Assert.Single(hotel.Rooms);
            Assert.Equal(ERoomType.DeluxeSuite, room.RoomType);
            Assert.Equal(5, room.Amount);
            Assert.NotEqual(0, room.Id);       // the database gave it an id
            Assert.Equal(1, room.HotelId);     // and linked it to its hotel
        }

        [Fact]
        public void GetHotelById_UnknownId_ReturnsNull()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var hotel = repository.GetHotelById(99);

            // Assert
            Assert.Null(hotel);
        }
    }
}