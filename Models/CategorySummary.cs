using Microsoft.Maui.Graphics;

namespace PersonalExpenseTracker.Models
{
    public class CategorySummary
    {
        public string Category { get; set; } = string.Empty;
        public double Amount { get; set; }
        public Color Color { get; set; } = Colors.White;
        public double RelativeWidth { get; set; }
    }
}
