
using System;
using UnityEngine;

public interface INotification
{
    void Send(string message);
}

public class EmailNotification : INotification
{
    public void Send(string message)
    {
        Debug.Log("Email sent: " + message);
    }
}

public class SmsNotification : INotification
{
    public void Send(string message)
    {
        Debug.Log("SMS sent: " + message);
    }
}

public class PushNotification : INotification
{
    public void Send(string message)
    {
        Debug.Log("Push notification sent: " + message);
    }
}

public enum NotificationType
{
    Email,
    Sms,
    Push
}

// Centralizes notification object creation.
public static class NotificationFactory
{
    public static INotification CreateNotification(
        NotificationType type)
    {
        switch (type)
        {
            case NotificationType.Email:
                return new EmailNotification();

            case NotificationType.Sms:
                return new SmsNotification();

            case NotificationType.Push:
                return new PushNotification();

            default:
                throw new ArgumentException(
                    "Invalid notification type!");
        }
    }
}

public class FactoryDemo : MonoBehaviour
{
    [ContextMenu("Run Factory Tests")]
    private void RunFactoryTests()
    {
        // Create notification objects.
        INotification email1 =
            NotificationFactory.CreateNotification(
                NotificationType.Email);

        INotification sms =
            NotificationFactory.CreateNotification(
                NotificationType.Sms);

        INotification push =
            NotificationFactory.CreateNotification(
                NotificationType.Push);

        INotification email2 =
            NotificationFactory.CreateNotification(
                NotificationType.Email);

        // Test notification behavior.
        email1.Send("Welcome!");
        sms.Send("Your verification code is 1234.");
        push.Send("A new update is available!");

        // Verify independent instances.
        Debug.Log(ReferenceEquals(email1, email2));

        // Verify object types.
        Debug.Log(email1 is EmailNotification);
        Debug.Log(sms is SmsNotification);
        Debug.Log(push is PushNotification);
        Debug.Log(email2 is EmailNotification);

        // Test invalid notification type.
        try
        {
            NotificationFactory.CreateNotification(
                (NotificationType)99);
        }
        catch (ArgumentException ex)
        {
            Debug.LogWarning(ex.Message);
        }

        // Verify continued execution after an exception.
        INotification sms2 =
            NotificationFactory.CreateNotification(
                NotificationType.Sms);

        sms2.Send("The system is working!");
    }
}
