namespace NotificationService.Services;

public interface INotificationSenderService
{
    Task SendNotificationAsync(string userId, string message);
} 