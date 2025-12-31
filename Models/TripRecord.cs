using SQLite;

namespace NavigationApp.Models
{
    /// Trip record entity.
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
