using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Globalization;

namespace Sala_FitnessMobile.Services
{
    public static class BookingReminderService
    {
        // Cheie pentru a nu notifica de 100 de ori
        private static string GetReminderKey(int bookingId, DateTime sessionDateTime)
        {
            // notifica o singură dată per booking, pentru acea dată
            return $"reminder_booking_{bookingId}_{sessionDateTime:yyyyMMdd}";
        }

        public static async Task CheckAndNotifyForTomorrowAsync()
        {
            if (!Session.IsLoggedIn)
                return;

            // “mâine” după data locală
            DateTime tomorrow = DateTime.Today.AddDays(1);

            // rezervările userului curent
            List<Booking> bookings = await App.Database.GetBookingsForUserAsync(Session.CurrentUser.Id);

            foreach (Booking booking in bookings)
            {
                // luăm ședința rezervată
                ClassSession session = await App.Database.GetClassSessionByIdAsync(booking.ClassSessionId);
                if (session == null)
                    continue;

                // StartDateTime e string: "yyyy-MM-dd HH:mm"
                if (!DateTime.TryParse(session.StartDateTime, out DateTime sessionDateTime))
                    continue;

                // dacă ședința e mâine
                if (sessionDateTime.Date != tomorrow.Date)
                    continue;

                // verificăm dacă am mai notificat deja
                string key = GetReminderKey(booking.Id, sessionDateTime);

                bool alreadyNotified = Preferences.Get(key, false);
                if (alreadyNotified)
                    continue;

                // notificăm
                await Shell.Current.DisplayAlert(
                    "Notificare",
                    $"Mâine ai o rezervare la {sessionDateTime:HH:mm}.",
                    "OK"
                );

                // marcăm ca notificată
                Preferences.Set(key, true);
            }
        }
    }
}
