using Microsoft.EntityFrameworkCore;
using SharedMessaging;

AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
{
    Console.Error.WriteLine($"FATAL UNHANDLED EXCEPTION: {args.ExceptionObject}");
};

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<Semester>();

builder.Services.AddHttpClient<TeacherClient>();

builder.Services.AddHttpClient<StudentClient>(client =>
{
    client.Timeout = Timeout.InfiniteTimeSpan;

    client.BaseAddress = new Uri(builder.Configuration["Services:StudentService"]!);
});

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddSingleton<HistoryQueuePublisher>();

builder.Services.AddHostedService<HistoryQueuePublisher>(sp =>
    sp.GetRequiredService<HistoryQueuePublisher>()
);

builder.Services.AddSingleton<HistoryCompletionWaiter>();

builder.Services.AddHostedService<HistoryCompletionWaiter>(sp =>
    sp.GetRequiredService<HistoryCompletionWaiter>()
);

var app = builder.Build();

app.MapControllers();

List<Teacher> teachers = builder.Configuration.GetSection("Teachers").Get<List<Teacher>>()
    ?? new List<Teacher>();

await app.StartAsync();

try
{
    using var scope = app.Services.CreateScope();

    var sem = scope.ServiceProvider.GetRequiredService<Semester>();

    await sem.Studing(teachers, app.Lifetime.ApplicationStopping);
}
finally
{
    await app.StopAsync();
}
app.Run();
