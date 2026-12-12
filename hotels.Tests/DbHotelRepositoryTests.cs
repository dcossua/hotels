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
                    Location = "Maldives",
                    Rating = 4.9f,
                    BoardBasis = EBoardBasis.AllInclusive,
                    DatesOfTravel = new List<string> { "2024-01-01", "2024-01-07" },
                    Rooms = new List<Room> { new Room { RoomType = ERoomType.DeluxeSuite, Amount = 5 } }
                },
                new Hotel
                {
                    Id = 2,
                    Name = "Hotel 2",
                    Location = "Swiss Alps",
                    Rating = 4.2f,
                    BoardBasis = EBoardBasis.BednBreakfast
                });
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
            var hotels = repository.GetHotels(new HotelFilter());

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

        [Fact]
        public void Add_NewHotel_SavesItWithIds()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);
            var hotel = new Hotel
            {
                Name = "Hotel 3",
                Rooms = new List<Room> { new Room { RoomType = ERoomType.FamilyRoom, Amount = 2 } }
            };

            // Act
            var saved = repository.Add(hotel);

            // Assert
            Assert.NotEqual(0, saved.Id);
            _db.ChangeTracker.Clear();
            var fromDb = repository.GetHotelById(saved.Id);
            Assert.NotNull(fromDb);
            Assert.Equal("Hotel 3", fromDb.Name);
            var room = Assert.Single(fromDb.Rooms);
            Assert.Equal(saved.Id, room.HotelId);
        }

        [Fact]
        public void Update_ExistingId_ChangesDataAndReplacesRooms()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);
            var newData = new Hotel
            {
                Name = "Renamed",
                Rooms = new List<Room>
                {
                    new Room { RoomType = ERoomType.BeachVilla, Amount = 1 },
                    new Room { RoomType = ERoomType.GardenRoom, Amount = 4 }
                }
            };

            // Act
            var updated = repository.Update(1, newData);

            // Assert
            Assert.NotNull(updated);
            _db.ChangeTracker.Clear();
            var fromDb = repository.GetHotelById(1);
            Assert.NotNull(fromDb);
            Assert.Equal("Renamed", fromDb.Name);
            Assert.Equal(2, fromDb.Rooms.Count);
            Assert.DoesNotContain(fromDb.Rooms, r => r.RoomType == ERoomType.DeluxeSuite);
            Assert.Equal(2, _db.Rooms.Count());   // the old room was deleted, not left orphaned
        }

        [Fact]
        public void Update_UnknownId_ReturnsNull()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var updated = repository.Update(99, new Hotel { Name = "Nobody" });

            // Assert
            Assert.Null(updated);
        }

        [Fact]
        public void Delete_ExistingId_RemovesHotelAndItsRooms()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var deleted = repository.Delete(1);

            // Assert
            Assert.True(deleted);
            _db.ChangeTracker.Clear();
            Assert.Null(repository.GetHotelById(1));
            Assert.Empty(_db.Rooms);
        }

        [Fact]
        public void Delete_UnknownId_ReturnsFalse()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var deleted = repository.Delete(99);

            // Assert
            Assert.False(deleted);
        }

        [Fact]
        public void GetHotels_FilterByLocation_IgnoresUpperAndLowerCase()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var hotels = repository.GetHotels(new HotelFilter { Location = "swiss" });

            // Assert
            var hotel = Assert.Single(hotels);
            Assert.Equal("Hotel 2", hotel.Name);
        }

        [Fact]
        public void GetHotels_FilterByMinRating_ReturnsOnlyBetterHotels()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var hotels = repository.GetHotels(new HotelFilter { MinRating = 4.5f });

            // Assert
            var hotel = Assert.Single(hotels);
            Assert.Equal("Hotel 1", hotel.Name);
        }

        [Fact]
        public void GetHotels_FilterByBoardBasis_ReturnsOnlyMatchingHotels()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act
            var hotels = repository.GetHotels(new HotelFilter { BoardBasis = EBoardBasis.BednBreakfast });

            // Assert
            var hotel = Assert.Single(hotels);
            Assert.Equal("Hotel 2", hotel.Name);
        }

        [Fact]
        public void GetHotels_SeveralFilters_AllMustMatch()
        {
            // Arrange
            var repository = new DbHotelRepository(_db);

            // Act: Hotel 1 is in the Maldives, but it is not B&B
            var hotels = repository.GetHotels(new HotelFilter
            {
                Location = "maldives",
                BoardBasis = EBoardBasis.BednBreakfast
            });

            // Assert
            Assert.Empty(hotels);
        }
    }
}