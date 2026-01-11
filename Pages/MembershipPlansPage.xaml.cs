using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;

namespace Sala_FitnessMobile.Pages
{
    public partial class MembershipPlansPage : ContentPage
    {
        private MembershipPlan selectedPlan;

        public MembershipPlansPage()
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

           
            await LoadData();

            
            bool isAdmin = Session.IsAdmin;

            addButton.IsVisible = isAdmin;
            deleteButton.IsVisible = isAdmin;
        }


        private async Task LoadData()
        {
            plansCollection.ItemsSource = await App.Database.GetMembershipPlansAsync();
            selectedPlan = null;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(MembershipPlanEditPage));
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MembershipPlan plan = e.CurrentSelection.FirstOrDefault() as MembershipPlan;
            if (plan == null) return;

            selectedPlan = plan;
            await Shell.Current.GoToAsync($"{nameof(MembershipPlanEditPage)}?Id={plan.Id}");
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (selectedPlan == null)
            {
                await DisplayAlert("Info", "Selectează un plan.", "OK");
                return;
            }

            await App.Database.DeleteMembershipPlanAsync(selectedPlan);
            await LoadData();
        }
    }
}
