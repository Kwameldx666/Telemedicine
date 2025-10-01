using Telemedicine.Views;
using Telemedicine.Views.Auth;


namespace Telemedicine
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(WelcomePage), typeof(WelcomePage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(DoctorListPage), typeof(DoctorListPage));
            Routing.RegisterRoute(nameof(DoctorDetailsPage), typeof(DoctorDetailsPage));
            Routing.RegisterRoute(nameof(NotificationPage), typeof(NotificationPage));
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Настройка нижней панели вкладок - для центральной кнопки
            var tabBar = Shell.Current.FindByName<TabBar>("TabBar");
            var addTab = tabBar?.Items.FirstOrDefault(x => x.Title == "Add");
            if (addTab != null)
            {
                // Можно настроить специальный вид кнопки Add
            }
        }
    }
}
