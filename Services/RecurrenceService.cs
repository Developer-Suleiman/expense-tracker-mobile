using PersonalExpenseTracker.Models;
using System;
using System.Collections.Generic;

namespace PersonalExpenseTracker.Services
{
    /// <summary>
    /// Service to handle recurring transaction calculations
    /// </summary>
    public static class RecurrenceService
    {
        public enum RecurrenceType
        {
            None,
            Daily,
            Weekly,
            Monthly,
            Yearly
        }

        /// <summary>
        /// Calculate projected monthly amount based on recurrence
        /// </summary>
        public static double CalculateMonthlyAmount(double amount, string recurrence)
        {
            if (string.IsNullOrWhiteSpace(recurrence) || recurrence == "None")
                return amount;

            return recurrence switch
            {
                "Daily" => Math.Round(amount * 30.44, 2), // Average days per month
                "Weekly" => Math.Round(amount * 4.29, 2), // Average weeks per month
                "Monthly" => amount,
                "Yearly" => Math.Round(amount / 12.0, 2),
                _ => amount
            };
        }

        /// <summary>
        /// Calculate projected yearly amount based on recurrence
        /// </summary>
        public static double CalculateYearlyAmount(double amount, string recurrence)
        {
            if (string.IsNullOrWhiteSpace(recurrence) || recurrence == "None")
                return amount;

            return recurrence switch
            {
                "Daily" => Math.Round(amount * 365.25, 2), // Account for leap years
                "Weekly" => Math.Round(amount * 52.14, 2), // Average weeks per year
                "Monthly" => Math.Round(amount * 12, 2),
                "Yearly" => amount,
                _ => amount
            };
        }

        /// <summary>
        /// Get recurrence display text with calculation
        /// </summary>
        public static string GetRecurrenceDisplay(double amount, string recurrence)
        {
            if (string.IsNullOrWhiteSpace(recurrence) || recurrence == "None")
                return "One-time";

            var monthlyAmount = CalculateMonthlyAmount(amount, recurrence);
            return $"{recurrence} (? €{monthlyAmount:N2}/month)";
        }

        /// <summary>
        /// Calculate total amount including all recurrences for a period
        /// </summary>
        public static double CalculateTotalForPeriod(List<Entries> entries, int days)
        {
            double total = 0;
            var endDate = DateTime.Now.AddDays(days);

            foreach (var entry in entries)
            {
                if (entry.Recurrence == "None")
                {
                    // One-time entry - include only if within period
                    if (entry.Date >= DateTime.Now && entry.Date <= endDate)
                        total += entry.Amount;
                }
                else
                {
                    // Calculate occurrences for recurrence
                    var occurrences = CalculateOccurrences(entry.Date, endDate, entry.Recurrence);
                    total += entry.Amount * occurrences;
                }
            }

            return Math.Round(total, 2);
        }

        /// <summary>
        /// Calculate number of occurrences within a date range
        /// </summary>
        private static int CalculateOccurrences(DateTime startDate, DateTime endDate, string recurrence)
        {
            if (startDate > endDate) return 0;

            var daysDiff = (int)(endDate - startDate).TotalDays;

            return recurrence switch
            {
                "Daily" => daysDiff + 1,
                "Weekly" => (int)Math.Floor(daysDiff / 7.0) + 1,
                "Monthly" => (int)Math.Floor(daysDiff / 30.44) + 1,
                "Yearly" => (int)Math.Floor(daysDiff / 365.25) + 1,
                _ => 1
            };
        }
    }
}
