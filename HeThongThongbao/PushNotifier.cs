public class PushNotifier : INotifier
{
    public void Send(String massege)
    {
        Console.WriteLine($"Sendding push notification: {massege}");
    }
}