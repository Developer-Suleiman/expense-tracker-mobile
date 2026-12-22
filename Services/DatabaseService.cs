using SQLite;
using PersonalExpenseTracker.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PersonalExpenseTracker.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;
        private static DatabaseService _instance;
        private static readonly object _lock = new object();

        private DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Entries>().Wait();
            _database.CreateTableAsync<User>().Wait();
        }

        /// <summary>
        /// Get singleton instance of DatabaseService
        /// </summary>
        public static DatabaseService GetInstance(string dbPath = null)
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        if (string.IsNullOrEmpty(dbPath))
                            dbPath = Path.Combine(FileSystem.AppDataDirectory, "expenses.db");
                        _instance = new DatabaseService(dbPath);
                    }
                }
            }
            return _instance;
        }

        /// <summary>
        /// Get all expenses for a specific user
        /// </summary>
        public Task<ObservableCollection<Entries>> GetExpensesAsync(int userId)
        {
            return Task.Run(async () =>
            {
                var expenses = await _database.Table<Entries>()
                    .Where(e => e.Type == "Expense" && e.UserId == userId)
                    .ToListAsync();
                return new ObservableCollection<Entries>(expenses);
            });
        }

        /// <summary>
        /// Get all incomes for a specific user
        /// </summary>
        public Task<ObservableCollection<Entries>> GetIncomesAsync(int userId)
        {
            return Task.Run(async () =>
            {
                var incomes = await _database.Table<Entries>()
                    .Where(e => e.Type == "Income" && e.UserId == userId)
                    .ToListAsync();
                return new ObservableCollection<Entries>(incomes);
            });
        }

        public Task<int> SaveEntryAsync(Entries entry)
        {
            return _database.InsertAsync(entry);
        }

        public Task<int> UpdateEntryAsync(Entries entry)
        {
            return _database.UpdateAsync(entry);
        }

        public Task<int> DeleteEntryAsync(Entries entry)
        {
            return _database.DeleteAsync(entry);
        }

        // User methods
        public Task<int> SaveUserAsync(User user)
        {
            return _database.InsertAsync(user);
        }

        /// <summary>
        /// Returns the user when the username and password are correct, otherwise null.
        /// Accounts created before passwords were hashed are upgraded on their next login.
        /// </summary>
        public async Task<User> GetUserAsync(string username, string password)
        {
            var user = await _database.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return null;
            }

            if (PasswordHasher.IsHashed(user.Password))
            {
                return PasswordHasher.Verify(password, user.Password) ? user : null;
            }

            // Old account with a plain-text password: check it, then replace it with a hash
            if (user.Password == password)
            {
                user.Password = PasswordHasher.Hash(password);
                await _database.UpdateAsync(user);
                return user;
            }

            return null;
        }

        public Task<bool> UserExistsAsync(string username)
        {
            return _database.Table<User>()
                .Where(u => u.Username == username)
                .CountAsync()
                .ContinueWith(t => t.Result > 0);
        }
    }
}

