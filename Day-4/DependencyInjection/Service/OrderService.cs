namespace DependencyInjection.Service
{
    public class OrderService
    {
        private readonly INotificationService _notificationService;

        public OrderService(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public void CreateOrder()
        {
            this._notificationService.DisplayMessage("Item1 Order placed successfully.");
        }
    }
}
