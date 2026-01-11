using SQLite;

namespace Sala_FitnessMobile.Models
{
    public class Trainer
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Phone { get; set; }

        public Trainer()
        {
            FullName = string.Empty;
            Phone = string.Empty;
        }

        public override string ToString()
        {
            return FullName;
        }
    }
}
