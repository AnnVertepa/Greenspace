# 🌱 Гринспейс — Дневник комнатных растений

Учебный проект на **ASP.NET Core MVC (.NET 10)**. Веб-приложение для ведения
дневника комнатных растений: пользователь добавляет растения, фиксирует события
ухода (полив, удобрение, пересадка, опрыскивание) и получает шаблонные советы
по уходу для трёх видов растений — кактуса, фикуса и орхидеи.

> **Текущий статус: этап «Каркас приложения» (8 баллов) — готов.**
> EF Core, авторизация и механизмы состояния (Session / Application / Cache /
> Cookies / QueryString) — следующие этапы.

---

## 📋 Реализовано на этапе «Каркас»

### Страницы (все свёрстаны, данные — заглушки)

| # | Страница | URL | Доступ (по ТЗ) |
|---|---|---|---|
| 1 | Главная | `/` | все |
| 2 | Вход | `/Account/Login` | гость |
| 3 | Регистрация | `/Account/Register` | гость |
| 4 | Мои растения | `/my-plants` или `/Plants` | авторизованные |
| 5 | Добавить растение | `/Plants/Create` | авторизованные |
| 6 | Страница растения | `/plants/{id}` | владелец |
| 7 | Редактировать растение | `/Plants/Edit/{id}` | владелец |
| 8 | Добавить событие ухода | `/Plants/AddCareEvent/{id}` | владелец |
| 9 | Профиль | `/Profile` | авторизованные |
| 10 | Админ-панель | `/admin` или `/Admin` | Admin |
| 11 | Управление пользователями | `/Admin/ManageUsers` | Admin |
| — | 404 / Ошибка | `/Shared/NotFound`, `/Shared/Error` | все |

### Свои маршруты (`Program.cs`)

```csharp
plants/{id:int}   → Plants/Details
my-plants         → Plants/Index
admin             → Admin/Index
{controller}/{action}/{id?} → default
Модели (Models/)
Role — Id, Name

User — Id, UserName, Email, PasswordHash, RoleId, Role

Plant — Id, Name, Species, Location, AcquiredAt, UserId, User,

[NotMapped] SpeciesKey (cactus / ficus / orchid по строке Species)

CareEvent — Id, PlantId, Plant, EventType, EventDate, Comment

CareTip — Id, SpeciesKey, TipType (Watering / Location / General), Text

ViewModels (Models/ViewModels/)
LoginViewModel, RegisterViewModel, PlantFormViewModel,
CareEventFormViewModel — с атрибутами валидации по ТЗ.

Сервисы-заглушки (Services/)
CareTipService — in-memory список из 9 советов (3 вида × 3 типа).
На этапе EF заменится на запросы к БД, интерфейс Get(speciesKey, tipType) сохранится.

SeedData — 2 пользователя (admin/user), 3 растения, 4 события ухода.
На этапе EF заменится на HasData в миграции.

Советы по уходу (плашки)
💧 Watering — показывается на странице растения, если есть совет для вида,
и после добавления события «Полив».

📍 Location — показывается всегда на странице растения, независимо
от того, правильное ли место (это стандартное напоминание + текущее место).

🌿 General — общий совет на карточке растения.
Стили и адаптивность
Bootstrap 5 + свои стили в wwwroot/css/site.css.

Зелёно-белая палитра: --gs-primary: #2e7d32, --gs-bg: #f4faf4.

Свои классы: .gs-navbar, .gs-hero, .gs-tip (+ .tip-location),
.plant-card, .gs-footer.

Адаптивная вёрстка: Bootstrap grid (col-12 col-sm-6 col-md-4),
мобильное меню (navbar-toggler). Проверено на ширине 375 / 768 / 1200 px.

Меню
Главная | Мои растения | Профиль | Админ-панель | Вход | Регистрация

На этапе авторизации пункты «Профиль» и «Админ-панель» будут скрываться
для гостей (User.Identity.IsAuthenticated / User.IsInRole("Admin")).
```

### 🚀 Запуск

dotnet restore
dotnet run
Приложение слушает http://localhost:5043

### 🗂️ Структура проекта
text
Greenspace/
├── Controllers/         Home, Account, Plants, Profile, Admin
├── Models/              Role, User, Plant, CareEvent, CareTip
│   └── ViewModels/      Login, Register, PlantForm, CareEventForm
├── Services/            CareTipService (советы), SeedData (заглушки)
├── Views/
│   ├── Home/            Index, Privacy
│   ├── Account/         Login, Register
│   ├── Plants/          Index, Create, Edit, Details, AddCareEvent
│   ├── Profile/         Index
│   ├── Admin/           Index, ManageUsers
│   └── Shared/          _Layout, _ValidationScriptsPartial, NotFound, Error
├── wwwroot/
│   ├── css/site.css     зелёная палитра, свои классы
│   └── lib/             Bootstrap 5, jQuery
├── Program.cs           DI + свои маршруты
├── Greenspace.csproj
└── README.md