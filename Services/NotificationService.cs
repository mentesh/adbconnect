using System;
using System.Windows;
using MaterialDesignThemes.Wpf;

namespace ADBConnect.Services
{
    public class NotificationService
    {
        private readonly SnackbarMessageQueue _messageQueue;

        public NotificationService()
        {
            _messageQueue = new SnackbarMessageQueue(TimeSpan.FromSeconds(3));
        }

        public SnackbarMessageQueue MessageQueue => _messageQueue;

        public void ShowSuccess(string message)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                _messageQueue.Enqueue(message, "סגור", () => { });
            });
        }

        public void ShowError(string message, string? details = null)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                var fullMessage = string.IsNullOrEmpty(details) ? message : $"{message}\n{details}";
                _messageQueue.Enqueue(fullMessage, "סגור", () => { });
                
                // Also show as dialog for errors
                MessageBox.Show(fullMessage, "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }

        public void ShowWarning(string message)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                _messageQueue.Enqueue(message, "סגור", () => { });
            });
        }

        public void ShowInfo(string message)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                _messageQueue.Enqueue(message);
            });
        }

        public void ShowDialog(string title, string message, MessageBoxImage icon = MessageBoxImage.Information)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, icon);
            });
        }

        public bool ShowConfirmation(string title, string message)
        {
            return Application.Current?.Dispatcher.Invoke(() =>
            {
                var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
                return result == MessageBoxResult.Yes;
            }) ?? false;
        }
    }
}

