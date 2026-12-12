using hotels.Data;
using hotels.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace hotels.Tests
{
    public class DatabaseSeederTests : IDisposable
    {
        private readonly string _filePath = Path.Combine(Path.GetTempPath(), $"hotels-test-{Guid.NewGuid()}.json");
        private readonly SqliteConnection _connection;
        private readonly HotelsDbContext _db;

        public DatabaseSeederTests()
        {
            // An empty in-memory database for each test
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<HotelsDbContext>()
                .UseSqlite(_connection)
                .Options;

            _db = new HotelsDbContext(options);
        }

        public void Dispose()
        {
            _db.Dispose();
            _connection.Dispose();

            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        [Fact]
        public void Seed_EmptyDatabase_LoadsHotelsFromJson()
        {
            // Arrange
            File.WriteAllText(_filePath, """
                [
                  {
                    "id": 1,
                    "name": "Hotel 1",
                    "boardBasis": "AllInclusive",
                    "rooms": [ { "roomType": "DeluxeSuite", "amount": 5 } ]
                  },
                  { "id": 2, "name": "Hotel 2" }
                ]
                """);

            // Act
            DatabaseSeeder.Seed(_db, _filePath);

            // Assert
            var hotels = _db.Hotels.Include(h => h.Rooms).OrderBy(h => h.Id).ToList();
            Assert.Equal(2, hotels.Count);
            Assert.Equal("Hotel 1", hotels[0].Name);
            Assert.Equal(EBoardBasis.AllInclusive, hotels[0].BoardBasis);
            var room = Assert.Single(hotels[0].Rooms);
            Assert.Equal(ERoomType.DeluxeSuite, room.RoomType);
            Assert.Equal(5, room.Amount);
        }

        [Fact]
        public void Seed_CalledTwice_DoesNotDuplicateHotels()
        {
            // Arrange
            File.WriteAllText(_filePath, """[ { "id": 1, "name": "Hotel 1" } ]""");

            // Act
            DatabaseSeeder.Seed(_db, _filePath);
            DatabaseSeeder.Seed(_db, _filePath);

            // Assert
            Assert.Equal(1, _db.Hotels.Count());
        }

        [Fact]
        public void Seed_FileDoesNotExist_CreatesEmptyDatabase()
        {
            // Act: we never create the file
            DatabaseSeeder.Seed(_db, _filePath);

            // Assert
            Assert.Empty(_db.Hotels);
        }
    }
}