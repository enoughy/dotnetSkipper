using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<TeacherService>();

builder.Services.AddSingleton<HistoryQueuePublisher>();

builder.Services.AddHttpClient<IJournal, JournalClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:JournalService"]!);
});

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddHttpClient<ExpellClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:SemesterService"]!);
});

builder.Services.AddLogging(loggingBuilder =>
{
    // Установите минимальный уровень логирования (например, Information)
    loggingBuilder.SetMinimumLevel(LogLevel.Information);

    // Добавьте источники логов (например, файлы, консоль)
    loggingBuilder.AddConsole(); // Логи в консоль
});

var instanceId = builder.Configuration["INSTANCE_ID"];

if (string.IsNullOrWhiteSpace(instanceId))
{
    throw new InvalidOperationException("INSTANCE_ID is not configured");
}
if (!int.TryParse(instanceId, out int number))
{
    throw new InvalidOperationException("INSTANCE_ID is not configured");
}

builder.Services.AddSingleton(new InstanceInfo { Id = number });

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

    await db.Database.OpenConnectionAsync();

    try
    {
        var connection = db.Database.GetDbConnection();

        await using var command = connection.CreateCommand();

        command.CommandText = "SELECT pg_advisory_lock(123456789)";

        await command.ExecuteNonQueryAsync();

        try
        {
            await db.Database.EnsureCreatedAsync();
        }
        finally
        {
            command.CommandText = "SELECT pg_advisory_unlock(123456789)";

            await command.ExecuteNonQueryAsync();
        }
    }
    finally
    {
        await db.Database.CloseConnectionAsync();
    }
}

app.MapControllers();

app.Run();
