using SQLite;

namespace Sala_FitnessMobile.Models
{
    public class Booking
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int UserId { get; set; }
        public int ClassSessionId { get; set; }

        [Ignore]
        public string DisplayText { get; set; } = "";
    }
}

