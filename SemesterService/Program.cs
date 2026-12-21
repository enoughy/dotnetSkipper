using Microsoft.EntityFrameworkCore;

AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
{
    Console.Error.WriteLine($"FATAL UNHANDLED EXCEPTION: {args.ExceptionObject}");
};

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<Semester>();
builder.Services.AddHttpClient<TeacherClient>();

builder.Services.AddHttpClient<StudentClient>(client =>
{
    client.Timeout = Timeout.InfiniteTimeSpan;
    client.BaseAddress = new Uri(
          builder.Configuration["Services:StudentService"]!
      );

});

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Configure the HTTP request pipeline.
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();



List<Teacher> teachers = config.GetSection("Teachers")
    .Get<List<Teacher>>() ?? new List<Teacher>();


Console.WriteLine($"{teachers[0].URL}");

using (var scope = app.Services.CreateScope())
{
    var sem = scope.ServiceProvider.GetRequiredService<Semester>();
    await sem.Studing(teachers); // <-- Обязательно await!
}

app.MapControllers();

//app.Run();
