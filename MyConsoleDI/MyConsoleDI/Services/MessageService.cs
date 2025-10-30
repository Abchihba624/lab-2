namespace MyConsoleDI.Services;

// Реализация интерфейса - сервис для работы с сообщениями
public class MessageService : IMessageService
{
    private string _lastMessage = string.Empty;

    public void SendMessage(string message)
    {
        _lastMessage = message;
        Console.WriteLine($"Отправлено сообщение: {message}");
    }

    public string ReceiveMessage()
    {
        return string.IsNullOrEmpty(_lastMessage)
            ? "Нет сообщений"
            : $"сообщение Получено: {_lastMessage}";
    }
}