using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Linq;

namespace Sala_FitnessMobile.Pages
{
    public partial class ClassTypesPage : ContentPage
    {
        private ClassType selectedType;

        public ClassTypesPage()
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

            addClassTypeButton.IsVisible = isAdmin;
            deleteSelectedButton.IsVisible = isAdmin;

            typesCollection.SelectionMode = isAdmin ? SelectionMode.Single : SelectionMode.None;

            if (!isAdmin)
            {
                selectedType = null;
            }
        }

        private async Task LoadData()
        {
            typesCollection.ItemsSource = await App.Database.GetClassTypesAsync();

            selectedType = null;
            typesCollection.SelectedItem = null;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate adăuga tipuri de clase.", "OK");
                return;
            }

            await Shell.Current.GoToAsync(nameof(ClassTypeEditPage));
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                typesCollection.SelectedItem = null;
                return;
            }

            ClassType type = e.CurrentSelection.FirstOrDefault() as ClassType;
            if (type == null) return;

            selectedType = type;
            await Shell.Current.GoToAsync($"{nameof(ClassTypeEditPage)}?Id={type.Id}");
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                await DisplayAlert("Acces interzis", "Doar administratorul poate șterge tipuri de clase.", "OK");
                return;
            }

            if (selectedType == null)
            {
                await DisplayAlert("Info", "Selectează un tip.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Confirmare", "Sigur vrei să ștergi tipul selectat?", "Da", "Nu");
            if (!confirm) return;

            await App.Database.DeleteClassTypeAsync(selectedType);
            await LoadData();
        }
    }
}
