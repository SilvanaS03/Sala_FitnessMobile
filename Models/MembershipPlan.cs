using SQLite;

namespace Sala_FitnessMobile.Models
{
    public class MembershipPlan
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; }
        public double MonthlyPrice { get; set; }
        public int DurationMonths { get; set; }

        public MembershipPlan()
        {
            Name = string.Empty;
            MonthlyPrice = 0;
            DurationMonths = 1;
        }
    }
}
