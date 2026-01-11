using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;
using System.Linq;

namespace Sala_FitnessMobile.Pages
{
    public partial class UsersPage : ContentPage
    {
        private User selectedUser;

        public UsersPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (Session.CurrentUser?.Role != "Admin")
            {
                await DisplayAlert("Acces interzis", "Doar Admin.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            usersCollection.ItemsSource = await App.Database.GetUsersAsync();
            selectedUser = null;
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedUser = e.CurrentSelection.FirstOrDefault() as User;
            if (selectedUser == null) return;

            await Shell.Current.GoToAsync($"{nameof(UserEditPage)}?id={selectedUser.Id}");
            usersCollection.SelectedItem = null;
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                await DisplayAlert("Eroare", "Selectează un user.", "OK");
                return;
            }

            await App.Database.DeleteUserAsync(selectedUser);
            usersCollection.ItemsSource = await App.Database.GetUsersAsync();
        }
    }
}
