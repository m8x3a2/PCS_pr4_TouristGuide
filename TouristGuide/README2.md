# Туристический путеводитель — ASP.NET Core MVC

## Стек технологий

| Что | Версия |
|-----|--------|
| .NET | 9.0 |
| ASP.NET Core MVC | 9.0 |
| Entity Framework Core | 9.0.x |
| База данных | SQL Server LocalDB (встроен в VS) |
| CSS-фреймворк | Bootstrap 5.3 (CDN, ничего устанавливать не нужно) |

---

## Структура проекта

```
TouristGuide/
├── Models/
│   ├── City.cs                   # Модель города
│   └── Attraction.cs             # Модель достопримечательности
│
├── Data/
│   └── ApplicationDbContext.cs   # Контекст EF Core + начальные данные (seed)
│
├── Controllers/
│   ├── CitiesController.cs       # Список городов + поиск + страница города
│   └── AttractionsController.cs  # Страница достопримечательности
│
├── Views/
│   ├── Cities/
│   │   ├── Index.cshtml          # Главная страница (список городов + поиск)
│   │   └── Details.cshtml        # Страница города
│   ├── Attractions/
│   │   └── Details.cshtml        # Страница достопримечательности
│   ├── Shared/
│   │   └── _Layout.cshtml        # Общий шаблон всех страниц
│   ├── _ViewStart.cshtml         # Подключает Layout
│   └── _ViewImports.cshtml       # Подключает тег-хелперы
│
├── wwwroot/
│   └── images/
│       ├── cities/               # Фото и гербы городов
│       └── attractions/          # Фото достопримечательностей
│
├── appsettings.json              # Строка подключения к БД
├── Program.cs                    # Точка входа, настройка сервисов
└── TouristGuide.csproj           # Зависимости проекта
```

---

## Первый запуск (по шагам)

### Шаг 1 — Создай проект в Visual Studio
- **File → New → Project**
- Выбери: **Веб-приложение ASP.NET Core (модель-представление-контроллер)**
- Назови: `TouristGuide`
- Фреймворк: **.NET 9.0**

### Шаг 2 — Скопируй файлы
Скопируй все папки и файлы из архива в папку проекта, **заменяя существующие**.

### Шаг 3 — Поменяй целевой фреймворк в .csproj
Открой `TouristGuide.csproj` и убедись что написано:
```xml
<TargetFramework>net9.0</TargetFramework>
```

### Шаг 4 — Установи NuGet-пакеты
**Tools → NuGet Package Manager → Package Manager Console**, выполни по очереди:

```powershell
Install-Package Microsoft.EntityFrameworkCore -Version 9.0.4
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 9.0.4
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 9.0.4
```

### Шаг 5 — Создай и примени миграцию
В той же **Package Manager Console**:

```powershell
Add-Migration InitialCreate
Update-Database
```

После этого автоматически создастся база данных LocalDB с таблицами Cities и Attractions.

### Шаг 6 — Добавь фотографии (опционально)
Положи изображения в папки `wwwroot/images/cities/` и `wwwroot/images/attractions/`.
Имена файлов должны совпадать с тем, что прописано в `ApplicationDbContext.cs`.

Стандартные имена для seed-данных:

| Файл | Путь в проекте |
|------|----------------|
| Фото Москвы | `wwwroot/images/cities/moscow.jpg` |
| Фото Санкт-Петербурга | `wwwroot/images/cities/spb.jpg` |
| Герб Москвы | `wwwroot/images/cities/moscow_coat.png` |
| Герб Петербурга | `wwwroot/images/cities/spb_coat.png` |
| Красная площадь | `wwwroot/images/attractions/red_square.jpg` |
| Эрмитаж | `wwwroot/images/attractions/hermitage.jpg` |

Если картинок нет — ничего страшного, вместо них будут серые заглушки "Нет фото".

### Шаг 7 — Запусти
Нажми **F5** (с отладкой) или **Ctrl+F5** (без отладки).
Откроется браузер на главной странице со списком городов.

---

## Как добавить новый город

1. Открой `Data/ApplicationDbContext.cs`
2. В методе `OnModelCreating` добавь новый город в `modelBuilder.Entity<City>().HasData(...)`:

```csharp
new City
{
    Id = 3,                          // следующий по порядку ID
    Name = "Казань",
    Region = "Республика Татарстан",
    Population = 1300000,
    History = "Казань основана в X веке...",
    CoatOfArmsPath = "/images/cities/kazan_coat.png",
    PhotoPath = "/images/cities/kazan.jpg"
},
```

3. Добавь достопримечательность для этого города:

```csharp
new Attraction
{
    Id = 3,                          // следующий по порядку ID
    Name = "Казанский кремль",
    Description = "Объект всемирного наследия ЮНЕСКО.",
    History = "Кремль построен в XVI веке после взятия Казани Иваном Грозным.",
    PhotoPath = "/images/attractions/kazan_kremlin.jpg",
    WorkingHours = "Ежедневно 8:00–20:00",
    TicketPrice = 200,               // null если вход бесплатный
    CityId = 3                       // должен совпадать с Id города выше!
},
```

4. Положи фото в соответствующие папки `wwwroot/images/`

5. Создай и примени новую миграцию:

```powershell
Add-Migration AddKazan
Update-Database
```

---

## Если нужно пересоздать БД с нуля

Например, после изменения seed-данных или моделей:

```powershell
Drop-Database
Update-Database
```

---

## Маршруты приложения

| URL | Что показывает |
|-----|----------------|
| `/` или `/Cities` | Главная — список всех городов |
| `/Cities?searchString=Москва` | Поиск города по названию |
| `/Cities/Details/1` | Страница города с ID = 1 |
| `/Attractions/Details/1` | Страница достопримечательности с ID = 1 |
