using System;
using System.Drawing;
using System.Windows.Forms;

namespace AdapterDemo;

public interface ITemperature
{
    double GetCelsius();
}

public class FahrenheitSensor
{
    private readonly double value;

    public FahrenheitSensor(double value) => this.value = value;
    public double GetFahrenheit() => value;
}

public class TemperatureAdapter : ITemperature
{
    private readonly FahrenheitSensor sensor;

    public TemperatureAdapter(FahrenheitSensor sensor)
    {
        this.sensor = sensor;
    }

    public double GetCelsius()
    {
        return (sensor.GetFahrenheit() - 32) * 5 / 9;
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Adapter — Конвертація температури";

        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(500, 250);
        MinimumSize = new Size(450, 280);
        Font = new Font("Segoe UI", 10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 4
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        for (int i = 0; i < 4; i++)
        {
            layout.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));
        }

        var label = new Label
        {
            Text = "Введіть температуру у °F:",
            AutoSize = true
        };

        var number = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = -1000,
            Maximum = 1000,
            DecimalPlaces = 2,
            Value = 68
        };

        var button = new Button
        {
            Text = "Конвертувати",
            AutoSize = true,
            Dock = DockStyle.Fill,
            Padding = new Padding(5)
        };

        var result = new Label
        {
            Text = "Результат:",
            AutoSize = true,
            Padding = new Padding(0, 10, 0, 0)
        };

        button.Click += (sender, e) =>
        {
            var sensor =
                new FahrenheitSensor((double)number.Value);

            ITemperature adapter =
                new TemperatureAdapter(sensor);

            result.Text =
                $"Температура: {adapter.GetCelsius():F2} °C";
        };

        layout.Controls.Add(label, 0, 0);
        layout.Controls.Add(number, 0, 1);
        layout.Controls.Add(button, 0, 2);
        layout.Controls.Add(result, 0, 3);

        Controls.Add(layout);
    }
}

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
