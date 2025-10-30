using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyConsoleDI.Models;
using MyConsoleDI.Services;

// СОЗДАЕМ ХОСТА (основной контейнер приложения)
var builder = Host.CreateApplicationBuilder(args);

// РЕГИСТРИРУЕМ СЕРВИСЫ В КОНТЕЙНЕРЕ DI
// Добавляем сервис сообщений как Singleton (один экземпляр на все приложение)
builder.Services.AddSingleton<IMessageService, MessageService>();

// Добавляем DataService как Transient (новый экземпляр при каждом запросе)
builder.Services.AddTransient<DataService>();

// Создаем хост
using IHost host = builder.Build();

// ПОЛУЧАЕМ СЕРВИСЫ ИЗ КОНТЕЙНЕРА
// Получаем сервис сообщений (автоматически создаст экземпляр MessageService)
var messageService = host.Services.GetRequiredService<IMessageService>();
var dataService = host.Services.GetRequiredService<DataService>();

// ИСПОЛЬЗУЕМ СЕРВИСЫ
Console.WriteLine("=== КОНСОЛЬНОЕ ПРИЛОЖЕНИЕ С DI ===");
Console.WriteLine();

// Используем сервис сообщений
messageService.SendMessage("Привет, мир!");
Console.WriteLine(messageService.ReceiveMessage());
Console.WriteLine();

// Используем DataService (который сам использует IMessageService)
dataService.ProcessData("Тестовые данные 123");
Console.WriteLine();

// Демонстрация работы с моделью
var user = new User { Name = "Иван", Age = 25 };
Console.WriteLine(user.ToString());
Console.WriteLine();

// Еще примеры использования
messageService.SendMessage("Второе сообщение");
dataService.ProcessData("Дополнительные данные");
Console.WriteLine();

// Показываем полученное сообщение
Console.WriteLine("Последнее сообщение: " + messageService.ReceiveMessage());
Console.WriteLine();

Console.WriteLine("Приложение завершило работу!");
Console.WriteLine("Нажмите любую клавишу для выхода...");
Console.ReadKey();

// Хост автоматически освободит ресурсы благодаря 'using'