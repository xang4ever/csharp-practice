using System.Reflection;
using System.Text.Json.Serialization;
using FinanceTracker.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Перечисления (например, цвет стикера) отдаём строками, а не числами.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddDbContext<FinanceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FinanceDb")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Finance Tracker API",
        Version = "v1",
        Description = "Учёт личных финансов: категории расходов, статьи расходов и транзакции."
    });

    // XML-комментарии контроллеров попадают в документацию Swagger.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});

// Разрешаем запросы с адресов, на которых обычно запускают фронтенд при разработке.
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins("http://localhost:5173", "http://localhost:8080")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

// На хостинге нет консоли для миграций, поэтому применяем их при запуске.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();
    await context.Database.MigrateAsync();
}

// Swagger доступен во всех средах, чтобы его можно было открыть и на хостинге.
app.UseSwagger();
app.UseSwaggerUI();

// Перенаправление на https нужно только при локальной разработке.
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Отдаём собранный интерфейс из папки wwwroot.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("Frontend");
app.MapControllers();

// Любой другой адрес открывает интерфейс.
app.MapFallbackToFile("index.html");

app.Run();