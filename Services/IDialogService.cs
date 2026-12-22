using System.Threading.Tasks;

namespace PersonalExpenseTracker.Services
{
    public interface IDialogService
    {
        Task DisplayAlert(string title, string message, string cancel);
        Task<bool> DisplayAlert(string title, string message, string accept, string cancel);
        Task<string> DisplayPromptAsync(string title, string message, string accept = "OK", string cancel = "Cancel", string placeholder = null, int maxLength = -1, Keyboard keyboard = null, string initialValue = "");
        Task<string> DisplayActionSheet(string title, string cancel, string destruction, params string[] buttons);
    }
}
