using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Text.RegularExpressions;

namespace RGR_prInzh
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private double TrapezoidalMethod(double a, double b, int n)
        {
            double h = (b - a) / n;
            double fa = Function(a);
            double fb = Function(b);

            // Проверка на ошибки вычисления
            if (double.IsNaN(fa) || double.IsNaN(fb))
            {
                return double.NaN;
            }

            double sum = (fa + fb) / 2;

            for (int i = 1; i < n; i++)
            {
                double x = a + i * h;
                double fx = Function(x);
                if (double.IsNaN(fx))
                {
                    return double.NaN;
                }
                sum += fx;
            }

            return sum * h;
        }

        private double Function(double x)
        {
            try
            {
                string expression = txtFunction.Text.ToLower().Replace(" ", "");

                // Сначала обрабатываем тригонометрические функции
                expression = ProcessTrigonometricFunctions(expression, x);

                // Затем заменяем константы и переменные
                expression = expression
                    .Replace("x", x.ToString(CultureInfo.InvariantCulture))
                    .Replace("pi", Math.PI.ToString(CultureInfo.InvariantCulture))
                    .Replace("e", Math.E.ToString(CultureInfo.InvariantCulture));

                return Convert.ToDouble(new DataTable().Compute(expression, null));
            }
            catch
            {
                return double.NaN;
            }
        }

        private string ProcessTrigonometricFunctions(string expression, double x)
        {
            // Обрабатываем функции пока есть что обрабатывать
            bool changed;
            do
            {
                changed = false;

                // Ищем тригонометрические функции
                Match match = Regex.Match(expression, @"(sin|cos|tan)\(([^()]+)\)");
                if (match.Success)
                {
                    string functionName = match.Groups[1].Value;
                    string innerExpression = match.Groups[2].Value;

                    // Вычисляем аргумент
                    double argument = EvaluateSimpleExpression(innerExpression, x);

                    // Вычисляем значение функции
                    double result = 0;
                    switch (functionName)
                    {
                        case "sin": result = Math.Sin(argument); break;
                        case "cos": result = Math.Cos(argument); break;
                        case "tan": result = Math.Tan(argument); break;
                    }

                    // Заменяем функцию на результат
                    expression = expression.Replace(match.Value, result.ToString(CultureInfo.InvariantCulture));
                    changed = true;
                }
            } while (changed);

            return expression;
        }

        private double EvaluateSimpleExpression(string expression, double x)
        {
            // Вычисляем простое выражение
            string expr = expression
                .Replace("x", x.ToString(CultureInfo.InvariantCulture))
                .Replace("pi", Math.PI.ToString(CultureInfo.InvariantCulture))
                .Replace("e", Math.E.ToString(CultureInfo.InvariantCulture));

            return Convert.ToDouble(new DataTable().Compute(expr, null));
        }

        private void PlotFunctionAndTrapezoids(double a, double b, int n)
        {
            if (chart1.Series.Count > 0)
            {
                chart1.Series.Clear();
            }

            // ФИКСИРУЕМ ГРАНИЦЫ ОСЕЙ
            ChartArea chartArea = chart1.ChartAreas[0];
            chartArea.AxisX.Minimum = a;
            chartArea.AxisX.Maximum = b;

            
            

            // Создание серий
            Series functionSeries = new Series("Функция");
            functionSeries.ChartType = SeriesChartType.Line;
            functionSeries.Color = Color.Blue;
            functionSeries.BorderWidth = 3;
            chart1.Series.Add(functionSeries);

            Series trapezoidSeries = new Series("Трапеции");
            trapezoidSeries.ChartType = SeriesChartType.Area;
            trapezoidSeries.Color = Color.FromArgb(50, Color.Red);
            trapezoidSeries.BorderColor = Color.Red;
            trapezoidSeries.BorderWidth = 1;
            chart1.Series.Add(trapezoidSeries);

            double h = (b - a) / n;

            // Гладкий график функции
            int pointsCount = 500;
            double step = (b - a) / pointsCount;

            for (int i = 0; i <= pointsCount; i++)
            {
                double x = a + i * step;
                double y = Function(x);
                if (!double.IsNaN(y) && !double.IsInfinity(y))
                {
                    functionSeries.Points.AddXY(x, y);
                }
            }

            // Трапеции
            for (int i = 0; i < n; i++)
            {
                double x1 = a + i * h;
                double x2 = a + (i + 1) * h;
                double y1 = Function(x1);
                double y2 = Function(x2);

                if (!double.IsNaN(y1) && !double.IsNaN(y2))
                {
                    trapezoidSeries.Points.AddXY(x1, 0);
                    trapezoidSeries.Points.AddXY(x1, y1);
                    trapezoidSeries.Points.AddXY(x2, y2);
                    trapezoidSeries.Points.AddXY(x2, 0);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(txtA.Text);
                double b = Convert.ToDouble(txtB.Text);
                int n = Convert.ToInt32(txtN.Text);

                if (n <= 0)
                {
                    MessageBox.Show("Количество разбиений должно быть положительным числом!");
                    return;
                }

                // Проверяем, что функция вычисляется корректно
                double testValue = Function(a);
                if (double.IsNaN(testValue))
                {
                    MessageBox.Show("Ошибка в функции! Проверьте синтаксис.\n\nПримеры корректных функций:\n• x*x + 2\n• sin(x)\n• cos(x)\n• 2*x + 1");
                    return;
                }

                double result = TrapezoidalMethod(a, b, n);

                if (double.IsNaN(result))
                {
                    MessageBox.Show("Ошибка при вычислении интеграла!\nПроверьте функцию и параметры.");
                    txtResult.Text = "Не число";
                }
                else
                {
                    txtResult.Text = result.ToString("F6");
                }

                // Строим график
                PlotFunctionAndTrapezoids(a, b, n);
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        
       

        private void btnExampleSin_Click(object sender, EventArgs e)
        {
            txtFunction.Text = "sin(x)";
        }

        private void btnExampleCos_Click(object sender, EventArgs e)
        {
            txtFunction.Text = "cos(x)";
        }

        
    }
}
