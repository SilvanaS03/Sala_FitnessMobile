using Sala_FitnessMobile.Models;
using Sala_FitnessMobile.Data;

namespace Sala_FitnessMobile.Pages
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            messageLabel.IsVisible = false;

           
            await App.Database.EnsureAdminAsync();

            string email = emailEntry.Text == null ? string.Empty : emailEntry.Text.Trim();
            string password = passwordEntry.Text == null ? string.Empty : passwordEntry.Text;

            
            if (email.Length == 0 || !email.Contains("@"))
            {
                messageLabel.Text = "Email invalid.";
                messageLabel.IsVisible = true;
                return;
            }

            if (password.Length < 4)
            {
                messageLabel.Text = "Parola prea scurtă.";
                messageLabel.IsVisible = true;
                return;
            }

            User user = await App.Database.GetUserByEmailAsync(email);

            if (user == null)
            {
                messageLabel.Text = "Utilizator inexistent.";
                messageLabel.IsVisible = true;
                return;
            }

            if (user.PasswordHash != password)
            {
                messageLabel.Text = "Parolă incorectă.";
                messageLabel.IsVisible = true;
                return;
            }

            Session.SignIn(user);

           
            if (Shell.Current is AppShell appShell)
            {
                appShell.UpdateFlyoutAccess();
            }

            await DisplayAlert("Info", "Autentificare reușită.", "OK");

           
            await Shell.Current.GoToAsync("//home");
        }
    }
}
