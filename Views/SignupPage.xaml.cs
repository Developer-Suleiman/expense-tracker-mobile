using Microsoft.Maui.Controls;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Views
{
    public partial class SignupPage : ContentPage
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        private async void OnSignupClicked(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text) ||
                string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please fill all fields.", "OK");
                return;
            }

            if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            if (PasswordEntry.Text.Length < 6)
            {
                await DisplayAlert("Error", "Password must be at least 6 characters.", "OK");
                return;
            }

            // Check if user exists
            var databaseService = DatabaseService.GetInstance();
            if (await databaseService.UserExistsAsync(UsernameEntry.Text.Trim()))
            {
                await DisplayAlert("Error", "Username already exists.", "OK");
                return;
            }

            // Save user
            var user = new User
            {
                Username = UsernameEntry.Text.Trim(),
                Email = EmailEntry.Text.Trim(),
                Password = PasswordHasher.Hash(PasswordEntry.Text)
            };

            await databaseService.SaveUserAsync(user);
            await DisplayAlert("Success", "Account created successfully! Please login.", "OK");

            // Clear form and go back
            UsernameEntry.Text = string.Empty;
            EmailEntry.Text = string.Empty;
            PasswordEntry.Text = string.Empty;
            ConfirmPasswordEntry.Text = string.Empty;

            await Navigation.PopAsync();
        }

        private async void OnLoginTapped(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}