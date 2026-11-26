using System;
using System.Drawing;
using System.Windows.Forms;

namespace StrategyDemo;

public interface IDiscountStrategy
{
    decimal Calculate(decimal price);
}

public class NoDiscount : IDiscountStrategy
{
    public decimal Calculate(decimal price) => price;
}

public class StudentDiscount : IDiscountStrategy
{
    public decimal Calculate(decimal price) => price * 0.90m;
}

public class VipDiscount : IDiscountStrategy
{
    public decimal Calculate(decimal price) => price * 0.80m;
}

public class ShoppingCart
{
    public IDiscountStrategy Strategy { get; set; } = new NoDiscount();

    public decimal GetTotal(decimal price)
    {
        return Strategy.Calculate(price);
    }
}

public class MainForm : Form
{
    private readonly ShoppingCart cart = new ShoppingCart();

    public MainForm()
    {
        Text = "Strategy — Розрахунок знижки";

        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(500, 300);
        MinimumSize = new Size(450, 330);
        Font = new Font("Segoe UI", 10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 6
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        for (int i = 0; i < 6; i++)
        {
            layout.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));
        }

        var priceLabel = new Label
        {
            Text = "Введіть ціну товару, грн:",
            AutoSize = true
        };

        var price = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 1000000,
            DecimalPlaces = 2,
            Value = 1000
        };

        var discountLabel = new Label
        {
            Text = "Оберіть тип знижки:",
            AutoSize = true
        };

        var type = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        type.Items.AddRange(new object[]
        {
            "Без знижки",
            "Студентська 10%",
            "VIP 20%"
        });

        type.SelectedIndex = 0;

        var button = new Button
        {
            Text = "Розрахувати",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(5)
        };

        var result = new Label
        {
            Text = "До сплати:",
            AutoSize = true,
            Padding = new Padding(0, 10, 0, 0)
        };

        button.Click += (sender, e) =>
        {
            cart.Strategy = type.SelectedIndex switch
            {
                1 => new StudentDiscount(),
                2 => new VipDiscount(),
                _ => new NoDiscount()
            };

            result.Text =
                $"До сплати: {cart.GetTotal(price.Value):F2} грн";
        };

        layout.Controls.Add(priceLabel, 0, 0);
        layout.Controls.Add(price, 0, 1);
        layout.Controls.Add(discountLabel, 0, 2);
        layout.Controls.Add(type, 0, 3);
        layout.Controls.Add(button, 0, 4);
        layout.Controls.Add(result, 0, 5);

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
