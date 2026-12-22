using Microsoft.Maui.Controls;
using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.ViewModels;
using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Views
{
    public partial class MainPage : ContentPage
    {
        private MainViewModel ViewModel => (MainViewModel)BindingContext;

        public MainPage()
        {
            InitializeComponent();
            var databaseService = DatabaseService.GetInstance();
            var dialogService = new DialogService(this);

            BindingContext = new MainViewModel(dialogService, databaseService, UserSession.CurrentUser.Id);
            UpdateDonutChart();

            var vm = (MainViewModel)BindingContext;
            vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.TotalIncome) ||
                    e.PropertyName == nameof(MainViewModel.TotalExpenses) ||
                    e.PropertyName == nameof(MainViewModel.TotalBalance))
                {
                    UpdateDonutChart();
                }
            };
        }

        private void UpdateDonutChart()
        {
            var vm = (MainViewModel)BindingContext;
            if (vm == null)
                return;

            IncomeExpenseChartView.Drawable = new DonutChartDrawable(() => vm.TotalIncome, () => vm.TotalExpenses);
            IncomeExpenseChartView.Invalidate();
        }

        private async void OnAddTransactionClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
                string.IsNullOrWhiteSpace(AmountEntry.Text) ||
                CategoryPicker.SelectedIndex == -1 ||
                !double.TryParse(AmountEntry.Text, out double amount) ||
                amount <= 0.09)
            {
                await DisplayAlert("Error", "Please fill all fields correctly and enter amount >= €0.10", "OK");
                return;
            }

            var recurrence = await DisplayActionSheet("Is this a recurring expense?", "Cancel", null, "One-time", "Daily", "Weekly", "Monthly", "Yearly");
            if (recurrence == "Cancel" || string.IsNullOrWhiteSpace(recurrence)) return;
            if (recurrence == "One-time") recurrence = "None";

            var entry = new Entries
            {
                Name = NameEntry.Text,
                Amount = Math.Round(amount, 2),
                Category = CategoryPicker.SelectedItem?.ToString() ?? "General",
                Date = DateTime.Now,
                Type = "Expense",
                UserId = UserSession.CurrentUser.Id,
                Recurrence = recurrence
            };

            await ViewModel.SaveExpenseAsync(entry);

            NameEntry.Text = string.Empty;
            AmountEntry.Text = string.Empty;
            CategoryPicker.SelectedIndex = -1;

            await DisplayAlert("Success", $"Expense added: €{amount:N2} ({recurrence})", "OK");
        }

        private async void OnAddIncomeClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IncomeSourceEntry.Text) ||
                string.IsNullOrWhiteSpace(IncomeAmountEntry.Text) ||
                !double.TryParse(IncomeAmountEntry.Text, out double amount) ||
                amount <= 0.09)
            {
                await DisplayAlert("Error", "Please fill all fields correctly and enter amount >= €0.10", "OK");
                return;
            }

            var recurrence = await DisplayActionSheet("Is this recurring income?", "Cancel", null, "One-time", "Daily", "Weekly", "Monthly", "Yearly");
            if (recurrence == "Cancel" || string.IsNullOrWhiteSpace(recurrence)) return;
            if (recurrence == "One-time") recurrence = "None";

            var entry = new Entries
            {
                Name = IncomeSourceEntry.Text,
                Category = IncomeSourceEntry.Text,
                Amount = Math.Round(amount, 2),
                Date = DateTime.Now,
                Type = "Income",
                UserId = UserSession.CurrentUser.Id,
                Recurrence = recurrence
            };

            await ViewModel.SaveIncomeAsync(entry);

            IncomeSourceEntry.Text = string.Empty;
            IncomeAmountEntry.Text = string.Empty;

            await DisplayAlert("Success", $"Income added: €{amount:N2} ({recurrence})", "OK");
        }
    }
}

