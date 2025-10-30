namespace MyConsoleDI.Services;

// Интерфейс - контракт для всех сервисов сообщений
public interface IMessageService
{
    void SendMessage(string message);
    string ReceiveMessage();
}