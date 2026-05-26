using TrainingApi.Repositories;
using TrainingApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры
builder.Services.AddControllers();

// Добавляем Swagger для тестирования API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Путь к JSON-файлу с данными
var dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "trainings.json");

// Регистрируем зависимости (Dependency Injection)
builder.Services.AddSingleton<ITrainingRepository>(new JsonTrainingRepository(dataPath));
builder.Services.AddScoped<ITrainingService, TrainingService>();

var app = builder.Build();

// Настройка Swagger в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Перенаправление HTTP на HTTPS
app.UseHttpsRedirection();

// Раздаём статические файлы (index.html, CSS, JS) из папки wwwroot
app.UseStaticFiles();

// При обращении к корню сайта перенаправляем на index.html
app.MapGet("/", () => Results.Redirect("/index.html"));

// Подключаем маршруты контроллеров (API)
app.MapControllers();

// Запускаем приложение
app.Run();