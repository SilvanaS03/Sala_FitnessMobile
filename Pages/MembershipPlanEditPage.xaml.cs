using Sala_FitnessMobile.Data;
using Sala_FitnessMobile.Models;

namespace Sala_FitnessMobile.Pages
{
    [QueryProperty(nameof(Id), "Id")]
    public partial class MembershipPlanEditPage : ContentPage
    {
        public string Id { get; set; }
        private MembershipPlan plan;

        public MembershipPlanEditPage()
        {
            InitializeComponent();
            plan = new MembershipPlan();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!Session.IsLoggedIn || !Session.IsAdmin)
            {
                await Shell.Current.GoToAsync("//home");
                return;
            }

            if (!string.IsNullOrWhiteSpace(Id) && int.TryParse(Id, out int planId))
            {
                List<MembershipPlan> all = await App.Database.GetMembershipPlansAsync();
                plan = all.FirstOrDefault(p => p.Id == planId) ?? new MembershipPlan();

                nameEntry.Text = plan.Name;
                priceEntry.Text = plan.MonthlyPrice.ToString();
                durationEntry.Text = plan.DurationMonths.ToString();
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string name = nameEntry.Text == null ? string.Empty : nameEntry.Text.Trim();
            string priceText = priceEntry.Text == null ? string.Empty : priceEntry.Text.Trim();
            string durationText = durationEntry.Text == null ? string.Empty : durationEntry.Text.Trim();

            if (name.Length == 0)
            {
                await DisplayAlert("Validare", "Numele este obligatoriu.", "OK");
                return;
            }

            if (!double.TryParse(priceText, out double price) || price <= 0)
            {
                await DisplayAlert("Validare", "Preț invalid.", "OK");
                return;
            }

            if (!int.TryParse(durationText, out int months) || months <= 0)
            {
                await DisplayAlert("Validare", "Durată invalidă.", "OK");
                return;
            }

            plan.Name = name;
            plan.MonthlyPrice = price;
            plan.DurationMonths = months;

            await App.Database.SaveMembershipPlanAsync(plan);
            await Shell.Current.GoToAsync("..");
        }
    }
}
