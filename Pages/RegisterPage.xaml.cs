using Sala_FitnessMobile.Models;

namespace Sala_FitnessMobile.Pages
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            messageLabel.IsVisible = false;

            string username = usernameEntry.Text == null ? string.Empty : usernameEntry.Text.Trim();
            string email = emailEntry.Text == null ? string.Empty : emailEntry.Text.Trim();
            string password = passwordEntry.Text == null ? string.Empty : passwordEntry.Text;

            if (username.Length == 0)
            {
                messageLabel.Text = "Username obligatoriu.";
                messageLabel.IsVisible = true;
                return;
            }

            if (email.Length == 0 || !email.Contains("@"))
            {
                messageLabel.Text = "Email invalid.";
                messageLabel.IsVisible = true;
                return;
            }

            if (password.Length < 4)
            {
                messageLabel.Text = "Parola prea scurtă (minim 4).";
                messageLabel.IsVisible = true;
                return;
            }

            User existingUser = await App.Database.GetUserByEmailAsync(email);
            if (existingUser != null)
            {
                messageLabel.Text = "Email deja folosit.";
                messageLabel.IsVisible = true;
                return;
            }

            User user = new User();
            user.Username = username;
            user.Email = email;
            user.PasswordHash = password; 
            user.Role = "User";

            await App.Database.SaveUserAsync(user);

            await DisplayAlert("Info", "Cont creat. Te poți autentifica.", "OK");
            await Shell.Current.GoToAsync("..");
        }
    }
}
