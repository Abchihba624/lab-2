namespace MyConsoleDI.Services;

public class DataService
{
    private readonly IMessageService _messageService;

    // Внедрение зависимости через конструктор
    // DI-контейнер автоматически передаст реализацию IMessageService
    public DataService(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public void ProcessData(string data)
    {
        _messageService.SendMessage($"Обрабатываем данные: {data}");
        Console.WriteLine($"Данные '{data}' обработаны!");
    }
}