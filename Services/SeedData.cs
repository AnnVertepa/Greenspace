using Greenspace.Data;
using Greenspace.Models;
using Microsoft.AspNetCore.Identity;

namespace Greenspace.Services;

public static class SeedData
{
    // Свойства, которые могут ожидать контроллеры
    public static Role AdminRole { get; set; } = null!;
    public static Role UserRole { get; set; } = null!;
    public static List<User> Users { get; set; } = new();
    public static List<Plant> Plants { get; set; } = new();
    public static List<CareEvent> CareEvents { get; set; } = new();

    public static void Initialize(ApplicationDbContext context)
    {
        // Если база уже заполнена видами, просто загружаем данные в списки для контроллеров
        if (context.PlantSpecies.Any()) 
        {
            AdminRole = context.Roles.FirstOrDefault(r => r.Name == "Admin")!;
            UserRole = context.Roles.FirstOrDefault(r => r.Name == "User")!;
            Users = context.Users.ToList();
            Plants = context.Plants.ToList();
            CareEvents = context.CareEvents.ToList();
            return; 
        }

        var hasher = new PasswordHasher<User>();

        // 1. Роли
        AdminRole = new Role { Name = "Admin" };
        UserRole = new Role { Name = "User" };
        context.Roles.AddRange(AdminRole, UserRole);
        context.SaveChanges();

        // 2. Виды растений (10 штук)
        var speciesList = new List<PlantSpecies>
        {
            new() { Name = "Фикус Бенджамина" },
            new() { Name = "Кактус Эхинокактус" },
            new() { Name = "Орхидея Фаленопсис" },
            new() { Name = "Сансевиерия (Щучий хвост)" },
            new() { Name = "Спатифиллум (Женское счастье)" },
            new() { Name = "Монстера деликатесная" },
            new() { Name = "Алоэ вера" },
            new() { Name = "Замиокулькас (Долларовое дерево)" },
            new() { Name = "Антуриум" },
            new() { Name = "Пахира водная" }
        };
        context.PlantSpecies.AddRange(speciesList);
        context.SaveChanges();

        // 2.1 Базовые рекомендации для списка (теперь всё логично и по категориям)
        context.PlantTips.AddRange(
            // --- Фикус ---
            new PlantTip { Species = "Фикус Бенджамина", Category = "General", Text = "Регулярно протирайте листья влажной тканью, чтобы стереть пыль." },
            new PlantTip { Species = "Фикус Бенджамина", Category = "Location", Text = "Любит яркий рассеянный свет, но боится прямых солнечных лучей и сквозняков." },
            new PlantTip { Species = "Фикус Бенджамина", Category = "Watering", Text = "Поливать обильно, когда верхний слой почвы подсохнет на 2-3 см." },

            // --- Кактус ---
            new PlantTip { Species = "Кактус Эхинокактус", Category = "General", Text = "Зимой нуждается в периоде покоя и прохладе для дальнейшего цветения." },
            new PlantTip { Species = "Кактус Эхинокактус", Category = "Location", Text = "Идеальное место — самый солнечный подоконник (южная сторона)." },
            new PlantTip { Species = "Кактус Эхинокактус", Category = "Watering", Text = "Поливать редко (раз в 2-3 недели летом, зимой — раз в месяц). Не допускайте застоя воды." },

            // --- Орхидея ---
            new PlantTip { Species = "Орхидея Фаленопсис", Category = "General", Text = "Не пересаживайте во время цветения, это может привести к сбросу бутонов." },
            new PlantTip { Species = "Орхидея Фаленопсис", Category = "Location", Text = "Ставьте на восточные или западные окна, защищая от прямого солнца." },
            new PlantTip { Species = "Орхидея Фаленопсис", Category = "Watering", Text = "Лучший способ — погружение горшка в воду на 15-20 минут раз в 7-10 дней." }
        );
        context.SaveChanges();

        // 3. Пользователи
        var admin = new User
        {
            UserName = "Admin",
            Email = "admin@greenspace.com",
            RoleId = AdminRole.Id
        };
        admin.PasswordHash = hasher.HashPassword(admin, "admin123");

        var user = new User
        {
            UserName = "PlantLover",
            Email = "user@greenspace.com",
            RoleId = UserRole.Id
        };
        user.PasswordHash = hasher.HashPassword(user, "user123");

        Users.AddRange(new[] { admin, user });
        context.Users.AddRange(Users);
        context.SaveChanges();
        
        // Растения и события ухода не добавляем, вы добавите их сами через интерфейс!
    }
}