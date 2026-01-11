using Sala_FitnessMobile.Models;
using Sala_FitnessMobile.Data;

namespace Sala_FitnessMobile.Pages
{
    public partial class BookingAddPage : ContentPage
    {
        private Booking editingBooking;

        public BookingAddPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!Session.IsLoggedIn)
            {
                await DisplayAlert("Eroare", "Trebuie să fii autentificat.", "OK");
                await Shell.Current.GoToAsync("//home");
                return;
            }

            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            var sessions = await App.Database.GetClassSessionsAsync();

            if (sessions.Count == 0)
            {
                await DisplayAlert(
                    "Info",
                    "Nu există ședințe disponibile. Creează mai întâi ședințe.",
                    "OK");
            }

            sessionPicker.ItemsSource = sessions;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (sessionPicker.SelectedItem == null)
            {
                await DisplayAlert("Eroare", "Selectează o ședință.", "OK");
                return;
            }

            ClassSession session = (ClassSession)sessionPicker.SelectedItem;

            Booking booking = new Booking
            {
                UserId = Session.CurrentUser.Id,
                ClassSessionId = session.Id
            };

            await App.Database.SaveBookingAsync(booking);
            await Shell.Current.GoToAsync("..");
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}

