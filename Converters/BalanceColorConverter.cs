using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace PersonalExpenseTracker.Converters
{
    public class BalanceColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is double balance)
            {
                // Red if negative, Green if positive, White if zero
                if (balance < 0)
                    return Colors.Red;
                else if (balance > 0)
                    return Colors.Green;
                else
                    return Colors.White;
            }
            return Colors.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
