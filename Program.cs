using Greenspace.Services;
using Greenspace.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Подключаем базу данных SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ВАЖНО: Меняем Singleton на Scoped, так как сервис теперь использует БД
builder.Services.AddScoped<CareTipService>();

var app = builder.Build();

// Автоматически применяем миграции и заполняем базу при старте
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate(); // Создаст БД, если её нет
        SeedData.Initialize(context); // Заполнит тестовыми данными
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка при инициализации БД.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "plant-details",
    pattern: "plants/{id:int}",
    defaults: new { controller = "Plants", action = "Details" });

app.MapControllerRoute(
    name: "my-plants",
    pattern: "my-plants",
    defaults: new { controller = "Plants", action = "Index" });

app.MapControllerRoute(
    name: "admin",
    pattern: "admin",
    defaults: new { controller = "Admin", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();