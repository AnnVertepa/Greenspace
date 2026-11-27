using Greenspace.Models;

namespace Greenspace.Services;

public static class SeedData
{
    public static readonly Role AdminRole = new() { Id = 1, Name = "Admin" };
    public static readonly Role UserRole  = new() { Id = 2, Name = "User" };

    public static readonly List<User> Users = new()
    {
        new() { Id = 1, UserName = "admin", Email = "admin@greenspace.local", RoleId = 1, Role = AdminRole },
        new() { Id = 2, UserName = "user",  Email = "user@greenspace.local",  RoleId = 2, Role = UserRole  }
    };

    public static readonly List<Plant> Plants = new()
    {
        new() { Id = 1, Name = "Кактус на окне", Species = "Кактус эхинокактус", Location = "Подоконник", AcquiredAt = new DateTime(2024, 5, 10), UserId = 1 },
        new() { Id = 2, Name = "Фикус в спальне", Species = "Фикус Бенджамина", Location = "Спальня", AcquiredAt = new DateTime(2024, 8, 2), UserId = 2 },
        new() { Id = 3, Name = "Орхидея", Species = "Орхидея фаленопсис", Location = "Ванная", AcquiredAt = new DateTime(2025, 1, 15), UserId = 1 }
    };

    public static readonly List<CareEvent> CareEvents = new()
    {
        new() { Id = 1, PlantId = 1, EventType = "Полив", EventDate = DateTime.Today.AddDays(-3), Comment = "Полил 200 мл" },
        new() { Id = 2, PlantId = 1, EventType = "Удобрение", EventDate = DateTime.Today.AddDays(-10) },
        new() { Id = 3, PlantId = 2, EventType = "Полив", EventDate = DateTime.Today.AddDays(-1) },
        new() { Id = 4, PlantId = 3, EventType = "Опрыскивание", EventDate = DateTime.Today.AddDays(-2) }
    };
}