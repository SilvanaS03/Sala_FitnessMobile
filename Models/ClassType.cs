using SQLite;

namespace Sala_FitnessMobile.Models
{
    public class ClassType
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; }

        public ClassType()
        {
            Name = string.Empty;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
