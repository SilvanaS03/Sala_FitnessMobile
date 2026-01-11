using SQLite;

namespace Sala_FitnessMobile.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; }

        public int MembershipPlanId { get; set; }

        public User()
        {
            Username = string.Empty;
            Email = string.Empty;
            PasswordHash = string.Empty;
            Role = "User";
            MembershipPlanId = 0; 
        }
    }
}
