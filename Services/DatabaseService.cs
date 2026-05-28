using NavigationApp.Models;
using SQLite;

namespace NavigationApp.Services
{
    /// <summary>
    /// Handles SQLite operations.
    /// </summary>
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;

        /// <summary>
        /// Set database path.
        /// </summary>
        public DatabaseService()
        {
            _dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "NavigationApp.db3"
            );
        }

        /// <summary>
        /// Init database and create tables.
        /// </summary>
        public async Task Init()
        {
            if (_database is not null)
                return;

            _database = new SQLiteAsyncConnection(
                _dbPath,
                SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);

            await _database.CreateTableAsync<TripRecord>();
        }

        /// <summary>
        /// Insert a trip.
        /// </summary>
        public async Task<int> SaveTripAsync(TripRecord trip)
        {
            await Init();
            return await _database!.InsertAsync(trip);
        }

        /// <summary>
        /// Get all trips.
        /// </summary>
        public async Task<List<TripRecord>> GetTripsAsync()
        {
            await Init();
            return await _database!.Table<TripRecord>()
                .OrderByDescending(trip => trip.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Delete a trip.
        /// </summary>
        public async Task<int> DeleteTripAsync(TripRecord trip)
        {
            await Init();
            return await _database!.DeleteAsync(trip);
        }

        /// <summary>
        /// Database file path.
        /// </summary>
        public string DatabasePath => _dbPath;
    }
}
