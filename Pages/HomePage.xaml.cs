using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;

namespace Sala_FitnessMobile.Pages
{
    public partial class HomePage : ContentPage
    {
        private bool isInitialized;
        private bool reminderShown;

        public HomePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!isInitialized)
            {
                isInitialized = true;
                await App.Database.EnsureAdminAsync();
            }

            UpdateUi();

            if (Session.IsLoggedIn && !reminderShown)
            {
                reminderShown = true;
                await ShowTomorrowBookingsReminder();
            }
        }

        private void UpdateUi()
        {
            if (Session.IsLoggedIn && Session.CurrentUser != null)
            {
                statusLabel.Text = "Logat: " + Session.CurrentUser.Username + " (" + Session.CurrentUser.Role + ")";
                loginButton.IsVisible = false;
                registerButton.IsVisible = false;
                logoutButton.IsVisible = true;
            }
            else
            {
                statusLabel.Text = "Neautentificat";
                loginButton.IsVisible = true;
                registerButton.IsVisible = true;
                logoutButton.IsVisible = false;
            }
        }

        private async Task ShowTomorrowBookingsReminder()
        {
            if (Session.CurrentUser == null)
                return;

            List<Booking> myBookings = await App.Database.GetBookingsForUserAsync(Session.CurrentUser.Id);
            if (myBookings.Count == 0)
                return;

           
            DateTime tomorrow = DateTime.Today.AddDays(1);

            List<ClassSession> allSessions = await App.Database.GetClassSessionsAsync();

            bool hasTomorrow = false;

            foreach (Booking booking in myBookings)
            {
                ClassSession session = allSessions.FirstOrDefault(s => s.Id == booking.ClassSessionId);
                if (session == null) continue;

                if (DateTime.TryParse(session.StartDateTime, out DateTime sessionDt))
                {
                    if (sessionDt.Date == tomorrow.Date)
                    {
                        hasTomorrow = true;
                        break;
                    }
                }
            }

            if (hasTomorrow)
            {
                await DisplayAlert("Reminder", "Ai o clasă programată mâine.", "OK");
            }
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            Session.SignOut();
            reminderShown = false;
            UpdateUi();
            await DisplayAlert("Info", "Logout efectuat.", "OK");
        }
    }
}
