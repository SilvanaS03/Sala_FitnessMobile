using Sala_FitnessMobile.Services;
using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Linq;

namespace Sala_FitnessMobile.Pages
{
    public partial class BookingsPage : ContentPage
    {
        private Booking? selectedBooking;

        public BookingsPage()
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
            await BookingReminderService.CheckAndNotifyForTomorrowAsync();
        }

        private async Task LoadDataAsync()
        {
            var bookings = await App.Database.GetBookingsForUserAsync(Session.CurrentUser.Id);

            var sessions = await App.Database.GetClassSessionsAsync();
            var types = await App.Database.GetClassTypesAsync();
            var trainers = await App.Database.GetTrainersAsync();

            foreach (var booking in bookings)
            {
                var session = sessions.FirstOrDefault(x => x.Id == booking.ClassSessionId);
                if (session == null)
                {
                    booking.DisplayText = "Ședință inexistentă";
                    continue;
                }

                var classType = types.FirstOrDefault(t => t.Id == session.ClassTypeId);
                var trainer = trainers.FirstOrDefault(tr => tr.Id == session.TrainerId);

                booking.DisplayText =
                    $"{session.StartDateTime} - {classType?.Name ?? "-"} (Trainer: {trainer?.FullName ?? "-"})";
            }

            bookingsCollection.ItemsSource = null;
            bookingsCollection.ItemsSource = bookings;

            selectedBooking = null;
            deleteButton.IsEnabled = false;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(BookingAddPage));
        }

        
        private void OnBookingTapped(object sender, TappedEventArgs e)
        {
            if (sender is not Frame frame) return;
            if (frame.BindingContext is not Booking booking) return;

            selectedBooking = booking;
            deleteButton.IsEnabled = true;
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (selectedBooking == null)
            {
                await DisplayAlert("Eroare", "Selectează o rezervare din listă.", "OK");
                return;
            }

            bool confirm = await DisplayAlert(
                "Confirmare",
                "Sigur dorești să ștergi rezervarea?",
                "Da", "Nu"
            );

            if (!confirm) return;

            await App.Database.DeleteBookingAsync(selectedBooking);

            selectedBooking = null;
            deleteButton.IsEnabled = false;

            await LoadDataAsync();
        }
    }
}
