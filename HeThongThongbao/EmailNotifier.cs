class EmailNotifier : INotifier
{
    public String Title { get; set; }
    public String Massege{ get; set; }
    public void Send(String massege)
    {
        Console.WriteLine($"Sendding email: {massege}");
    }
}