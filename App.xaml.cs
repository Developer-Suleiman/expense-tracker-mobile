namespace PersonalExpenseTracker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Set MainPage to LoginPage with Navigation
            MainPage = new NavigationPage(new Views.LoginPage());
        }
    }
}