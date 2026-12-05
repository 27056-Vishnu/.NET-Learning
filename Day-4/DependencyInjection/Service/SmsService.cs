namespace DependencyInjection.Service
{
    public class SmsService : INotificationService
    {
        public void DisplayMessage(string message)
        {
            Console.WriteLine($"This is SMS service {message}");
        }
    }
}
