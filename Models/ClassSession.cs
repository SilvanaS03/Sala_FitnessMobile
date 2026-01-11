using SQLite;

namespace Sala_FitnessMobile.Models
{
    public class ClassSession
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int TrainerId { get; set; }
        public int ClassTypeId { get; set; }

        public string StartDateTime { get; set; }
        public int Capacity { get; set; }

        public ClassSession()
        {
            StartDateTime = string.Empty;
            Capacity = 0;
        }

        
        [Ignore]
        public string DisplayText =>
            $"{StartDateTime} | Locuri disponibile: {Capacity}";
    }
}
