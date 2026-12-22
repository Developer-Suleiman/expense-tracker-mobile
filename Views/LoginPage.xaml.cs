using Microsoft.Maui.Controls;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter username and password.", "OK");
                return;
            }

            // Check credentials
            var databaseService = DatabaseService.GetInstance();
            var user = await databaseService.GetUserAsync(UsernameEntry.Text.Trim(), PasswordEntry.Text);
            
            if (user != null)
            {
                // Set current user session
                UserSession.CurrentUser = user;
                
                // Navigate to MainPage
                Application.Current.MainPage = new NavigationPage(new MainPage());
            }
            else
            {
                await DisplayAlert("Error", "Invalid credentials.", "OK");
                PasswordEntry.Text = string.Empty;
            }
        }

        private async void OnSignupTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignupPage());
        }
    }
}