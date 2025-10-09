public class NotificationService
{
    private readonly List<INotifier> _notifiers;
    public NotificationService(List<INotifier> notifiers)
    {
        _notifiers = notifiers;
    }
    public void SendNotificationToAll(string massege)
    {
        foreach (var notifier in _notifiers)
        {
            notifier.Send(massege);
        }
    }
}