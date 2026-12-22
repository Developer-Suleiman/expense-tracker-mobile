using System;
using System.ComponentModel;
using SQLite;

namespace PersonalExpenseTracker.Models
{
    public class Entries : INotifyPropertyChanged
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Link to User
        public int UserId { get; set; }

        private string _name;
        private double _amount;
        private DateTime _date;
        private string _category;
        private string _type;
        private string _recurrence; // None, Daily, Weekly, Monthly, Yearly

        public string Name
        {
            get => _name;
            set { if (_name != value) { _name = value; OnPropertyChanged(nameof(Name)); } }
        }
        
        public double Amount
        {
            get => _amount;
            set { if (_amount != value) { _amount = value; OnPropertyChanged(nameof(Amount)); } }
        }
        
        public DateTime Date
        {
            get => _date;
            set { if (_date != value) { _date = value; OnPropertyChanged(nameof(Date)); } }
        }
        
        public string Category
        {
            get => _category;
            set { if (_category != value) { _category = value; OnPropertyChanged(nameof(Category)); } }
        }

        public string Type
        {
            get => _type;
            set { if (_type != value) { _type = value; OnPropertyChanged(nameof(Type)); } }
        }

        /// <summary>
        /// Recurrence type: None, Daily, Weekly, Monthly, Yearly
        /// </summary>
        public string Recurrence
        {
            get => _recurrence ?? "None";
            set { if (_recurrence != value) { _recurrence = value; OnPropertyChanged(nameof(Recurrence)); } }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
