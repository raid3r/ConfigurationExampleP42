using ConfigurationExampleP42.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Конфігурація додатка
IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory()) // Встановлюємо базовий шлях для пошуку файлу конфігурації
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true) // Додаємо файл конфігурації у форматі JSON
    .Build();

var host = new HostBuilder() // Створюємо хост для додатка
    .ConfigureServices(services =>
    {

        var useTransport = configuration.GetValue<string>("UseTransport");

        services.AddSingleton<IConfiguration>(configuration); // Реєструємо конфігурацію як сервіс
        services.AddSingleton<MyApp>();
        services.AddSingleton<TestSender>();
        if (useTransport == "test")
        {
            services.AddSingleton<IMessageTransport, TestMessageTransport>();
        }
        if (useTransport == "email")
        {
            services.AddSingleton<IMessageTransport, EmailMessageTransport>();
        }
        services.Configure<TestMessageTransportSettings>(configuration.GetSection("TestMessageTransportSettings"));
        services.Configure<EmailMessageTransportSettings>(configuration.GetSection("EmailMessageTransportSettings"));
    })
    .Build();


var app = host.Services.GetRequiredService<MyApp>();
app.Run();












//var app = new MyApp(configuration);
//app.Run();

//var apiKey = configuration["ApiKey"];
//var timeout = configuration.GetValue<int>("Timeout", 10);
//bool enabled = configuration.GetValue<bool>("MyService:Enabled", false);

//Console.WriteLine($"API Key: {apiKey}");
//Console.WriteLine($"Timeout: {timeout}");

//if (enabled)
//{   
//    var service = configuration.GetRequiredSection("MyService").Get<SomeService>();


//    service.PrintInfo();
//}
//else
//{
//    Console.WriteLine("Service is disabled.");
//}