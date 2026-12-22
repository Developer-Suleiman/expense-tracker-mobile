using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace PersonalExpenseTracker.Views
{
    public class DonutChartDrawable : IDrawable
    {
        private readonly Func<double> _incomeGetter;
        private readonly Func<double> _expenseGetter;

        public DonutChartDrawable(Func<double> incomeGetter, Func<double> expenseGetter)
        {
            _incomeGetter = incomeGetter;
            _expenseGetter = expenseGetter;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var income = Math.Max(0, _incomeGetter());
            var expense = Math.Max(0, _expenseGetter());
            var total = income + expense;

            var centerX = dirtyRect.Center.X;
            var centerY = dirtyRect.Center.Y;
            var radius = Math.Min(dirtyRect.Width, dirtyRect.Height) * 0.38f;
            var strokeSize = 24f;

            canvas.StrokeSize = strokeSize;
            canvas.StrokeLineCap = LineCap.Round;

            if (total > 0)
            {
                float startAngle = -90f;

                if (income > 0)
                {
                    var incomeSweep = 360f * (float)(income / total);
                    canvas.StrokeColor = Colors.Green;
                    canvas.DrawArc(centerX - radius, centerY - radius, radius * 2, radius * 2, startAngle, incomeSweep, false, false);
                    startAngle += incomeSweep;
                }

                if (expense > 0)
                {
                    var expenseSweep = 360f * (float)(expense / total);
                    canvas.StrokeColor = Colors.Red;
                    canvas.DrawArc(centerX - radius, centerY - radius, radius * 2, radius * 2, startAngle, expenseSweep, false, false);
                }
            }

            var innerRadius = radius * 0.62f;
            canvas.FillColor = Color.FromArgb("#1E1F22");
            canvas.FillCircle(centerX, centerY, innerRadius);

            var balanceText = income > expense ? "Income" : expense > income ? "Spent" : "Balanced";
            canvas.FontColor = Colors.White;
            canvas.DrawString(balanceText, centerX - 30, centerY - 12, 60, 24, HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }
}

