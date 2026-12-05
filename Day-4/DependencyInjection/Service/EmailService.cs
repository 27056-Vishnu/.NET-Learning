namespace DependencyInjection.Service
{
    public class EmailService : INotificationService
    {
        public void DisplayMessage(string message)
        {
            Console.WriteLine($"This is Email service {message}");
        }
    }
}
