using Sala_FitnessMobile.Pages;
using Microsoft.Maui.Controls;
using Sala_FitnessMobile.Data;


namespace Sala_FitnessMobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));

            Routing.RegisterRoute(nameof(TrainerEditPage), typeof(TrainerEditPage));
            Routing.RegisterRoute(nameof(ClassTypeEditPage), typeof(ClassTypeEditPage));
            Routing.RegisterRoute(nameof(ClassSessionEditPage), typeof(ClassSessionEditPage));
            Routing.RegisterRoute(nameof(MembershipPlanEditPage), typeof(MembershipPlanEditPage));
            Routing.RegisterRoute(nameof(BookingAddPage), typeof(BookingAddPage));

            Routing.RegisterRoute(nameof(UserEditPage), typeof(UserEditPage));

            
            UpdateFlyoutAccess();
        }

        public void UpdateFlyoutAccess()
        {
            FlyoutBehavior = Session.IsLoggedIn ? FlyoutBehavior.Flyout : FlyoutBehavior.Disabled;
        }
    }
}
