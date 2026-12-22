using PersonalExpenseTracker.Models;

namespace PersonalExpenseTracker.Services
{
    /// <summary>
    /// Tracks the currently logged-in user session
    /// </summary>
    public static class UserSession
    {
        public static User CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
