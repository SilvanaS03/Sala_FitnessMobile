using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Linq;

namespace Sala_FitnessMobile.Pages
{
    public partial class TrainersPage : ContentPage
    {
        private Trainer selectedTrainer;

        public TrainersPage()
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
            await LoadData();
        }

        private void ApplyRoleRestrictions()
        {
            bool isAdmin = Session.IsAdmin;

            addTrainerButton.IsVisible = isAdmin;
            deleteSelectedButton.IsVisible = isAdmin;

            
            trainersCollection.SelectionMode = isAdmin ? SelectionMode.Single : SelectionMode.None;

            if (!isAdmin)
            {
                selectedTrainer = null;
            }
        }

        private async Task LoadData()
        {
            List<Trainer> trainers = await App.Database.GetTrainersAsync();
            trainersCollection.ItemsSource = trainers;

            selectedTrainer = null;
            trainersCollection.SelectedItem = null;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate adăuga traineri.", "OK");
                return;
            }

            await Shell.Current.GoToAsync(nameof(TrainerEditPage));
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                
                trainersCollection.SelectedItem = null;
                return;
            }

            Trainer trainer = e.CurrentSelection.FirstOrDefault() as Trainer;
            if (trainer == null) return;

            selectedTrainer = trainer;

            await Shell.Current.GoToAsync($"{nameof(TrainerEditPage)}?Id={trainer.Id}");
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate șterge traineri.", "OK");
                return;
            }

            if (selectedTrainer == null)
            {
                await DisplayAlert("Info", "Selectează un trainer.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Confirmare", "Sigur vrei să ștergi trainerul selectat?", "Da", "Nu");
            if (!confirm) return;

            await App.Database.DeleteTrainerAsync(selectedTrainer);
            await LoadData();
        }
    }
}

