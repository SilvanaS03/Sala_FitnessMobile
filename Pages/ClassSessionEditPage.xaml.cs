using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Linq;

namespace Sala_FitnessMobile.Pages
{
    [QueryProperty(nameof(Id), "id")]
    public partial class ClassSessionEditPage : ContentPage
    {
        public string Id { get; set; }

        private ClassSession currentSession;

        public ClassSessionEditPage()
        {
            InitializeComponent();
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
                await DisplayAlert("Acces interzis", "Doar administratorul poate edita ședințe.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            trainerPicker.ItemsSource = await App.Database.GetTrainersAsync();
            classTypePicker.ItemsSource = await App.Database.GetClassTypesAsync();

            currentSession = null;

            if (!string.IsNullOrWhiteSpace(Id) && int.TryParse(Id, out int idValue))
            {
                currentSession = await App.Database.GetClassSessionByIdAsync(idValue);
            }

            if (currentSession == null)
            {
                currentSession = new ClassSession();
                datePicker.Date = DateTime.Today;
                timePicker.Time = new TimeSpan(10, 0, 0);
                capacityEntry.Text = "20";
                return;
            }

            if (DateTime.TryParse(currentSession.StartDateTime, out DateTime parsed))
            {
                datePicker.Date = parsed.Date;
                timePicker.Time = parsed.TimeOfDay;
            }

            capacityEntry.Text = currentSession.Capacity.ToString();

            if (trainerPicker.ItemsSource is List<Trainer> trainers)
                trainerPicker.SelectedItem = trainers.FirstOrDefault(t => t.Id == currentSession.TrainerId);

            if (classTypePicker.ItemsSource is List<ClassType> types)
                classTypePicker.SelectedItem = types.FirstOrDefault(c => c.Id == currentSession.ClassTypeId);
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate salva modificări.", "OK");
                return;
            }

            if (trainerPicker.SelectedItem == null || classTypePicker.SelectedItem == null)
            {
                await DisplayAlert("Eroare", "Selectează antrenor și tipul clasei.", "OK");
                return;
            }

            if (!int.TryParse(capacityEntry.Text, out int capacity) || capacity <= 0)
            {
                await DisplayAlert("Eroare", "Capacitate invalidă.", "OK");
                return;
            }

            Trainer trainer = (Trainer)trainerPicker.SelectedItem;
            ClassType type = (ClassType)classTypePicker.SelectedItem;

            DateTime start = datePicker.Date.Add(timePicker.Time);

            currentSession.TrainerId = trainer.Id;
            currentSession.ClassTypeId = type.Id;
            currentSession.StartDateTime = start.ToString("yyyy-MM-dd HH:mm");
            currentSession.Capacity = capacity;

            await App.Database.SaveClassSessionAsync(currentSession);
            await Shell.Current.GoToAsync("..");
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
