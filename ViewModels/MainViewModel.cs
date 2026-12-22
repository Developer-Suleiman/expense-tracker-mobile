using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;
using PersonalExpenseTracker.Models;
using PersonalExpenseTracker.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;







namespace PersonalExpenseTracker.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly DatabaseService _databaseService;
        private readonly int _currentUserId;

        public ObservableCollection<Entries> Expenses { get; } = new();
        public ObservableCollection<Entries> Incomes { get; } = new();

        [ObservableProperty]
        private ObservableCollection<Entries> filteredExpenses = new();

        [ObservableProperty]
        private ObservableCollection<Entries> filteredIncomes = new();

        [ObservableProperty]
        private double totalExpenses;

        [ObservableProperty]
        private double totalIncome;

        [ObservableProperty]
        private double totalBalance;

        [ObservableProperty]
        private double projectedMonthlyExpenses;

        [ObservableProperty]
        private double projectedMonthlyIncome;

        [ObservableProperty]
        private double projectedMonthlyBalance;

        public ObservableCollection<CategorySummary> ExpenseCategoryBreakdown { get; } = new();

        [ObservableProperty]
        private string searchText = string.Empty;



        public MainViewModel(IDialogService dialogService, DatabaseService databaseService, int userId)
        {
            _dialogService = dialogService;
            _databaseService = databaseService;
            _currentUserId = userId;

            LoadDataAsync();

            Expenses.CollectionChanged += (s, e) => { UpdateTotals(); UpdateFilteredExpenses(); };
            Incomes.CollectionChanged += (s, e) => { UpdateTotals(); UpdateFilteredIncomes(); };
        }

        private async void LoadDataAsync()
        {
            var expenses = await _databaseService.GetExpensesAsync(_currentUserId);
            foreach (var exp in expenses)
            {
                Expenses.Add(exp);
            }

            var incomes = await _databaseService.GetIncomesAsync(_currentUserId);
            foreach (var inc in incomes)
            {
                Incomes.Add(inc);
            }

            UpdateTotals();
            UpdateFilteredExpenses();
            UpdateFilteredIncomes();
        }

        private void UpdateTotals()
        {
            // Calculate one-time totals
            TotalExpenses = Expenses.Sum(e => e.Amount);
            TotalIncome = Incomes.Sum(i => i.Amount);

            TotalExpenses = TotalExpenses < 0 ? 0 : Math.Round(TotalExpenses, 2);
            TotalIncome = TotalIncome < 0 ? 0 : Math.Round(TotalIncome, 2);

            // Math Logic: Balance = Income - Expenses
            TotalBalance = Math.Round(TotalIncome - TotalExpenses, 2);

            // Calculate projected monthly amounts (including recurring transactions)
            ProjectedMonthlyExpenses = CalculateProjectedMonthly(Expenses);
            ProjectedMonthlyIncome = CalculateProjectedMonthly(Incomes);
            ProjectedMonthlyBalance = Math.Round(ProjectedMonthlyIncome - ProjectedMonthlyExpenses, 2);

            UpdateCategoryBreakdown();
        }

        private void UpdateCategoryBreakdown()
        {
            ExpenseCategoryBreakdown.Clear();

            var grouped = Expenses
                .GroupBy(e => e.Category)
                .Select(g => new CategorySummary
                {
                    Category = g.Key,
                    Amount = Math.Round(g.Sum(x => x.Amount), 2),
                    Color = GetCategoryColor(g.Key)
                })
                .OrderByDescending(x => x.Amount)
                .ToList();

            var maxAmount = grouped.Any() ? grouped.Max(x => x.Amount) : 0;

            foreach (var item in grouped)
            {
                item.RelativeWidth = maxAmount > 0 ? Math.Max(20, (item.Amount / maxAmount) * 180) : 0;
                ExpenseCategoryBreakdown.Add(item);
            }
        }

        private Color GetCategoryColor(string category)
        {
            return category?.ToLowerInvariant() switch
            {
                "food" => Color.FromArgb("#789D8E"),
                "shopping" => Color.FromArgb("#6200EA"),
                "bills" => Color.FromArgb("#1E88E5"),
                "transport" => Color.FromArgb("#E27D7D"),
                _ => Color.FromArgb("#C8C8C8")
            };
        }




        private double CalculateProjectedMonthly(ObservableCollection<Entries> entries)
        {
            double total = 0;

            foreach (var entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry.Recurrence) || entry.Recurrence == "None")
                {
                    // One-time entries are not included in monthly projections.
                    continue;
                }

                total += RecurrenceService.CalculateMonthlyAmount(entry.Amount, entry.Recurrence);
            }

            return Math.Round(total, 2);
        }


        private void UpdateFilteredExpenses()
        {
            FilteredExpenses.Clear();
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? Expenses.OrderByDescending(e => e.Date)
                : Expenses.Where(e => e.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                      e.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                          .OrderByDescending(e => e.Date);
            foreach (var item in filtered)
            {
                FilteredExpenses.Add(item);
            }
        }

        private void UpdateFilteredIncomes()
        {
            FilteredIncomes.Clear();
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? Incomes.OrderByDescending(i => i.Date)
                : Incomes.Where(i => i.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                     i.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(i => i.Date);
            foreach (var item in filtered)
            {
                FilteredIncomes.Add(item);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            UpdateFilteredExpenses();
            UpdateFilteredIncomes();
        }

        public async Task SaveExpenseAsync(Entries entry)
        {
            await _databaseService.SaveEntryAsync(entry);
            Expenses.Add(entry);
        }

        public async Task SaveIncomeAsync(Entries entry)
        {
            await _databaseService.SaveEntryAsync(entry);
            Incomes.Add(entry);
        }

        [RelayCommand]
        private async Task EditExpenseAsync(Entries expense)
        {
            var newName = await _dialogService.DisplayPromptAsync("Edit Name", "Update the description:", initialValue: expense.Name);
            if (string.IsNullOrWhiteSpace(newName)) return;

            var newAmountStr = await _dialogService.DisplayPromptAsync("Edit Amount", "Update the cost:", keyboard: Keyboard.Numeric, initialValue: expense.Amount.ToString());
            if (string.IsNullOrWhiteSpace(newAmountStr) || !double.TryParse(newAmountStr, out var newAmount) || newAmount <= 0.09) return;

            var newCat = await _dialogService.DisplayActionSheet("Edit Category", "Cancel", null, "Shopping", "Food", "Bills", "Transport", "Other");
            if (newCat == "Cancel" || string.IsNullOrWhiteSpace(newCat)) return;

            var recurrence = await _dialogService.DisplayActionSheet("Edit Recurrence", "Cancel", null, "None", "Daily", "Weekly", "Monthly", "Yearly");
            if (recurrence == "Cancel" || string.IsNullOrWhiteSpace(recurrence)) return;

            expense.Name = newName;
            expense.Amount = Math.Round(newAmount, 2);
            expense.Category = newCat;
            expense.Recurrence = recurrence;
            await _databaseService.UpdateEntryAsync(expense);
            UpdateTotals();
        }

        [RelayCommand]
        private async Task EditIncomeAsync(Entries income)
        {
            var newName = await _dialogService.DisplayPromptAsync("Edit Name", "Update the income source:", initialValue: income.Name);
            if (string.IsNullOrWhiteSpace(newName)) return;

            var newAmountStr = await _dialogService.DisplayPromptAsync("Edit Amount", $"Update amount for {income.Name}:", keyboard: Keyboard.Numeric, initialValue: income.Amount.ToString());
            if (string.IsNullOrWhiteSpace(newAmountStr) || !double.TryParse(newAmountStr, out var newAmount) || newAmount <= 0.09) return;

            var recurrence = await _dialogService.DisplayActionSheet("Edit Recurrence", "Cancel", null, "None", "Daily", "Weekly", "Monthly", "Yearly");
            if (recurrence == "Cancel" || string.IsNullOrWhiteSpace(recurrence)) return;

            income.Name = newName;
            income.Amount = Math.Round(newAmount, 2);
            income.Category = income.Name;
            income.Recurrence = recurrence;
            await _databaseService.UpdateEntryAsync(income);
            UpdateTotals();
        }

        [RelayCommand]
        private async Task DeleteExpenseAsync(Entries expense)
        {
            var confirm = await _dialogService.DisplayAlert("Delete", $"Delete {expense.Name}?", "Yes", "No");
            if (confirm)
            {
                await _databaseService.DeleteEntryAsync(expense);
                Expenses.Remove(expense);
            }
        }

        [RelayCommand]
        private async Task DeleteIncomeAsync(Entries income)
        {
            var confirm = await _dialogService.DisplayAlert("Delete", $"Delete {income.Name}?", "Yes", "No");
            if (confirm)
            {
                await _databaseService.DeleteEntryAsync(income);
                Incomes.Remove(income);
            }
        }
    }
}