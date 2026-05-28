using SQLite;

namespace NavigationApp.Models
{
    /// <summary>
    /// Captured GPS point stored locally in SQLite.
    /// </summary>
    public class TripRecord
    {
        /// Primary Key.
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// Alphanumeric, max 10.
        public string TripId { get; set; } = string.Empty;

        /// Latitude.
        public double Latitude { get; set; }

        /// Longitude.
        public double Longitude { get; set; }

        /// Horizontal accuracy in meters, when available.
        public double? Accuracy { get; set; }

        /// Altitude in meters, when available.
        public double? Altitude { get; set; }

        /// Save time.
        public DateTime Timestamp { get; set; }

        /// Optional note.
        public string Description { get; set; } = string.Empty;

        /// Time zone id.
        public string TimeZone { get; set; } = string.Empty;

        /// Optional image path.
        public string ImagePath { get; set; } = string.Empty;
    }
}
