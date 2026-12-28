using HistoryService.HistoryAppService;
using HistoryService.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedMessaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<HistoryAppService>();

builder.Services.AddSingleton<HistoryQueuePublisher>();

builder.Services.AddHostedService(sp => sp.GetRequiredService<HistoryQueuePublisher>());

builder.Services.AddHostedService<HistoryQueueConsumer>();

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
var app = builder.Build();

app.MapControllers();

app.Run();
