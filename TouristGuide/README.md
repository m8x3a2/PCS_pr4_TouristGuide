# Туристический путеводитель — ASP.NET Core MVC

## Структура проекта

```
TouristGuide/
├── Models/
│   ├── City.cs              # Модель города
│   └── Attraction.cs        # Модель достопримечательности
├── Data/
│   └── ApplicationDbContext.cs   # Контекст EF Core + seed-данные
├── Controllers/
│   ├── CitiesController.cs       # Index (список+поиск), Details (город)
│   └── AttractionsController.cs  # Details (достопримечательность)
├── Views/ 
│   ├── Cities/
│   │   ├── Index.cshtml     # Главная страница со списком городов
│   │   └── Details.cshtml   # Страница города + его достопримечательности
│   ├── Attractions/
│   │   └── Details.cshtml   # Страница достопримечательности
│   ├── Shared/
│   │   └── _Layout.cshtml   # Общий шаблон
│   ├── _ViewStart.cshtml
│   └── _ViewImports.cshtml
├── wwwroot/
│   └── images/
│       ├── cities/          # Фото городов сюда
│       └── attractions/     # Фото достопримечательностей сюда
├── appsettings.json         # Строка подключения к БД
├── Program.cs
└── TouristGuide.csproj
```

## Шаги для запуска

### 1. Создай проект в Visual Studio
- Тип: **Веб-приложение ASP.NET Core (модель-представление-контроллер)**
- Скопируй все файлы из этого архива в проект (заменяя существующие)

### 2. Установи NuGet-пакеты
Через **Tools → NuGet Package Manager → Package Manager Console**:
```
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
```

### 3. Создай миграцию и базу данных
В **Package Manager Console**:
```
Add-Migration InitialCreate
Update-Database
```

### 4. Добавь фотографии (необязательно)
Положи изображения в:
- `wwwroot/images/cities/moscow.jpg`
- `wwwroot/images/attractions/red_square.jpg`
- и т.д.

Или просто запусти — будут заглушки "Нет фото".

### 5. Запусти (F5 или Ctrl+F5)
Откроется браузер на странице со списком городов.

## Что уже реализовано
- Список городов с поиском по названию
- Карточки городов (фото, название, регион, население)
- Страница города с историей, гербом, списком достопримечательностей
- Страница достопримечательности (фото, история, часы работы, цена)
- Seed-данные: Москва и Санкт-Петербург с достопримечательностями
- Bootstrap 5 для красивого интерфейса
