public class SmsNotifier : INotifier
{
    public void Send(String message) {
        Console.WriteLine($"Sendding Sms: {message}");
    }
}