using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Linq;

namespace Sala_FitnessMobile.Pages
{
    [QueryProperty(nameof(Id), "Id")]
    public partial class ClassTypeEditPage : ContentPage
    {
        public string Id { get; set; }
        private ClassType classType;

        public ClassTypeEditPage()
        {
            InitializeComponent();
            classType = new ClassType();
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
                await DisplayAlert("Acces interzis", "Doar administratorul poate edita tipuri de clase.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            if (!string.IsNullOrWhiteSpace(Id) && int.TryParse(Id, out int typeId))
            {
                List<ClassType> all = await App.Database.GetClassTypesAsync();
                classType = all.FirstOrDefault(t => t.Id == typeId) ?? new ClassType();
                nameEntry.Text = classType.Name;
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
            if (name.Length == 0)
            {
                await DisplayAlert("Validare", "Numele este obligatoriu.", "OK");
                return;
            }

            classType.Name = name;
            await App.Database.SaveClassTypeAsync(classType);
            await Shell.Current.GoToAsync("..");
        }
    }
}
