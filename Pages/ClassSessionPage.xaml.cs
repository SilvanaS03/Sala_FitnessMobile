using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Linq;

namespace Sala_FitnessMobile.Pages
{
    public partial class ClassSessionsPage : ContentPage
    {
        private ClassSession selectedSession;

        public ClassSessionsPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!Session.IsLoggedIn)
            {
                await DisplayAlert("Info", "Trebuie să fii autentificat.", "OK");
                await Shell.Current.GoToAsync("//home");
                return;
            }

            ApplyRoleRestrictions();
            await LoadDataAsync();
        }

        private void ApplyRoleRestrictions()
        {
            bool isAdmin = Session.IsAdmin;

            addSessionButton.IsVisible = isAdmin;
            deleteSelectedButton.IsVisible = isAdmin;

            sessionsCollection.SelectionMode = isAdmin ? SelectionMode.Single : SelectionMode.None;

            if (!isAdmin)
            {
                selectedSession = null;
            }
        }

        private async Task LoadDataAsync()
        {
            sessionsCollection.ItemsSource = await App.Database.GetClassSessionsAsync();

            selectedSession = null;
            sessionsCollection.SelectedItem = null;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate adăuga ședințe.", "OK");
                return;
            }

            await Shell.Current.GoToAsync(nameof(ClassSessionEditPage));
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                sessionsCollection.SelectedItem = null;
                return;
            }

            ClassSession session = e.CurrentSelection.FirstOrDefault() as ClassSession;
            if (session == null)
                return;

            selectedSession = session;

            await Shell.Current.GoToAsync($"{nameof(ClassSessionEditPage)}?id={session.Id}");

            sessionsCollection.SelectedItem = null;
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate șterge ședințe.", "OK");
                return;
            }

            if (selectedSession == null)
            {
                await DisplayAlert("Info", "Selectează o sesiune din listă.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Confirm", "Ștergi sesiunea selectată?", "Da", "Nu");
            if (!confirm)
                return;

            await App.Database.DeleteClassSessionAsync(selectedSession);
            await LoadDataAsync();
        }
    }
}
