using Sala_FitnessMobile.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Sala_FitnessMobile.Data;

namespace Sala_FitnessMobile.Pages
{
    [QueryProperty(nameof(UserId), "id")]
    public partial class UserEditPage : ContentPage
    {
        private User editingUser;
        private List<MembershipPlan> membershipPlans = new();

        public UserEditPage()
        {
            InitializeComponent();
        }

        private int userId;
        public int UserId
        {
            set
            {
                userId = value;
                _ = LoadUserAsync(userId);
            }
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

           
            if (Session.CurrentUser?.Role != "Admin")
            {
                await DisplayAlert("Acces interzis", "Doar Admin poate modifica useri.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            
            rolePicker.ItemsSource = new List<string> { "Admin", "User" };

            
            membershipPlans = await App.Database.GetMembershipPlansAsync();
            planPicker.ItemsSource = membershipPlans;
            planPicker.ItemDisplayBinding = new Binding("Name");

            
            if (editingUser != null)
            {
                rolePicker.SelectedItem = editingUser.Role == "Admin" ? "Admin" : "User";

               
                var selectedPlan = membershipPlans.FirstOrDefault(p => p.Id == editingUser.MembershipPlanId);
                if (selectedPlan != null)
                    planPicker.SelectedItem = selectedPlan;

                
                passwordEntry.IsVisible = false;
            }
            else
            {
               
                if (rolePicker.SelectedIndex < 0)
                    rolePicker.SelectedItem = "User";

                
                passwordEntry.IsVisible = true;
            }
        }


        private async Task LoadUserAsync(int id)
        {
            if (id <= 0)
            {
                
                editingUser = null;
                return;
            }

            editingUser = await App.Database.GetUserByIdAsync(id);

            if (editingUser == null)
            {
                await DisplayAlert("Eroare", "Userul nu a fost găsit.", "OK");
                return;
            }

            usernameEntry.Text = editingUser.Username;
            emailEntry.Text = editingUser.Email;

            rolePicker.SelectedIndex = editingUser.Role == "Admin" ? 0 : 1;

            
            if (membershipPlans != null && membershipPlans.Count > 0)
            {
                var selectedPlan = membershipPlans.FirstOrDefault(p => p.Id == editingUser.MembershipPlanId);
                if (selectedPlan != null)
                    planPicker.SelectedItem = selectedPlan;
            }

            
            passwordEntry.Text = "";
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string username = usernameEntry.Text?.Trim() ?? "";
            string email = emailEntry.Text?.Trim() ?? "";
            string password = passwordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(username))
            {
                await DisplayAlert("Eroare", "Username obligatoriu.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                await DisplayAlert("Eroare", "Email invalid.", "OK");
                return;
            }

            if (rolePicker.SelectedIndex < 0)
            {
                await DisplayAlert("Eroare", "Selectează un rol.", "OK");
                return;
            }

            if (planPicker.SelectedItem == null)
            {
                await DisplayAlert("Eroare", "Selectează un membership plan.", "OK");
                return;
            }

            string role = rolePicker.SelectedIndex == 0 ? "Admin" : "User";
            MembershipPlan selectedPlan = (MembershipPlan)planPicker.SelectedItem;

            User user = editingUser ?? new User();
            user.Username = username;
            user.Email = email;
            user.Role = role;
            user.MembershipPlanId = selectedPlan.Id;

            
            if (user.Id == 0)
            {
                if (string.IsNullOrWhiteSpace(password))
                {
                    await DisplayAlert("Eroare", "Parola este obligatorie pentru user nou.", "OK");
                    return;
                }

                user.PasswordHash = password;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(password))
                    user.PasswordHash = password;
            }

            await App.Database.SaveUserAsync(user);
            await Shell.Current.GoToAsync("..");
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
