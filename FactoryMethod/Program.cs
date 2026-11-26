using System;
using System.Drawing;
using System.Windows.Forms;

namespace FactoryMethodDemo;

public interface INotification
{
    string Send(string message);
}

public class EmailNotification : INotification
{
    public string Send(string message) => $"Email: {message}";
}

public class SmsNotification : INotification
{
    public string Send(string message) => $"SMS: {message}";
}

public abstract class NotificationCreator
{
    public abstract INotification CreateNotification();

    public string Notify(string message)
    {
        INotification notification = CreateNotification();
        return notification.Send(message);
    }
}

public class EmailCreator : NotificationCreator
{
    public override INotification CreateNotification() => new EmailNotification();
}

public class SmsCreator : NotificationCreator
{
    public override INotification CreateNotification() => new SmsNotification();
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
