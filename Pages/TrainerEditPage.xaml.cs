using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;

namespace Sala_FitnessMobile.Pages
{
    [QueryProperty(nameof(Id), "Id")]
    public partial class TrainerEditPage : ContentPage
    {
        public string Id { get; set; }
        private Trainer trainer;

        public TrainerEditPage()
        {
            InitializeComponent();
            trainer = new Trainer();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!Session.IsLoggedIn)
            {
                await Shell.Current.GoToAsync("//home");
                return;
            }

            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate edita traineri.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            if (!string.IsNullOrWhiteSpace(Id) && int.TryParse(Id, out int trainerId))
            {
                Trainer existing = await App.Database.GetTrainerAsync(trainerId);
                if (existing != null)
                {
                    trainer = existing;
                    nameEntry.Text = trainer.FullName;
                    phoneEntry.Text = trainer.Phone;
                }
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate salva modificări.", "OK");
                return;
            }

            string name = nameEntry.Text == null ? string.Empty : nameEntry.Text.Trim();
            string phone = phoneEntry.Text == null ? string.Empty : phoneEntry.Text.Trim();

            if (name.Length == 0)
            {
                await DisplayAlert("Validare", "Numele este obligatoriu.", "OK");
                return;
            }

            trainer.FullName = name;
            trainer.Phone = phone;

            await App.Database.SaveTrainerAsync(trainer);
            await Shell.Current.GoToAsync("..");
        }
    }
}

