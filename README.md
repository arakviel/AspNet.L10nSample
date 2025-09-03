# ASP.NET Core Localization Sample

Навчальний приклад локалізації REST API в ASP.NET Core Web API для студентів.

## 📋 Зміст

- [Огляд проєкту](#огляд-проєкту)
- [Функціональність](#функціональність)
- [Структура проєкту](#структура-проєкту)
- [Налаштування та запуск](#налаштування-та-запуск)
- [Тестування локалізації](#тестування-локалізації)
- [Архітектура локалізації](#архітектура-локалізації)
- [Приклади використання](#приклади-використання)
- [Навчальні завдання](#навчальні-завдання)

## 🎯 Огляд проєкту

Цей проєкт демонструє повну реалізацію локалізації в ASP.NET Core Web API з підтримкою трьох мов:
- 🇺🇸 **Англійська** (en-US) - мова за замовчуванням
- 🇺🇦 **Українська** (uk-UA)
- 🇵🇱 **Польська** (pl-PL)

## ✨ Функціональність

### Основні можливості:
- ✅ Автоматичне визначення культури з різних джерел
- ✅ Локалізовані повідомлення помилок та успіху
- ✅ Підтримка множинних способів передачі культури
- ✅ Custom middleware для обробки культури
- ✅ Демонстраційні API endpoints
- ✅ Готові HTTP запити для тестування

### Способи визначення культури (за пріоритетом):
1. **Query параметр**: `?culture=uk-UA`
2. **Custom заголовок**: `X-Culture: uk-UA`
3. **Cookie**: `Culture=uk-UA`
4. **Accept-Language заголовок**: `Accept-Language: uk-UA,uk;q=0.9`
5. **За замовчуванням**: `en-US`

## 📁 Структура проєкту

```
AspNet.LocalizationSample/
├── Controllers/
│   ├── ProductsController.cs      # API для роботи з товарами
│   ├── UsersController.cs         # API для роботи з користувачами
│   └── WeatherController.cs       # API прогнозу погоди
├── Models/
│   ├── Product.cs                 # Моделі товарів та DTOs
│   ├── User.cs                    # Моделі користувачів та DTOs
│   └── Weather.cs                 # Моделі погоди та DTOs
├── Services/
│   ├── ILocalizationService.cs    # Інтерфейс сервісу локалізації
│   └── LocalizationService.cs     # Реалізація сервісу локалізації
├── Middleware/
│   └── CultureMiddleware.cs       # Custom middleware для культури
├── Resources/
│   ├── SharedResources.resx       # Ресурси англійською (за замовчуванням)
│   ├── SharedResources.uk-UA.resx # Ресурси українською
│   └── SharedResources.pl-PL.resx # Ресурси польською
├── Program.cs                     # Конфігурація додатку
└── AspNet.LocalizationSample.http # HTTP запити для тестування
```

## 🚀 Налаштування та запуск

### Вимоги:
- .NET 9.0 SDK
- Visual Studio 2022 / VS Code / JetBrains Rider

### Кроки запуску:

1. **Клонування репозиторію:**
```bash
git clone <repository-url>
cd AspNet.LocalizationSample
```

2. **Відновлення пакетів:**
```bash
dotnet restore
```

3. **Запуск додатку:**
```bash
dotnet run
```

4. **Відкриття в браузері:**
```
http://localhost:5018
```

## 🧪 Тестування локалізації

### Використання HTTP файлу:
1. Відкрийте `AspNet.LocalizationSample.http` у вашому IDE
2. Виконайте запити для тестування різних сценаріїв локалізації

### Основні тестові сценарії:

#### 1. Тестування визначення культури:
```http
# Англійська (за замовчуванням)
GET http://localhost:5018/api/users/cultures

# Українська через query параметр
GET http://localhost:5018/api/users/cultures?culture=uk-UA

# Польська через заголовок
GET http://localhost:5018/api/users/cultures
X-Culture: pl-PL
```

#### 2. Тестування API з локалізацією:
```http
# Отримання товарів українською
GET http://localhost:5018/api/products?culture=uk-UA

# Створення користувача з польськими повідомленнями
POST http://localhost:5018/api/users?culture=pl-PL
Content-Type: application/json

{
  "name": "Jan Kowalski",
  "email": "jan@example.com"
}
```

## 🏗️ Архітектура локалізації

### 1. Конфігурація в Program.cs:
```csharp
// Додавання сервісів локалізації
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddScoped<ILocalizationService, LocalizationService>();

// Налаштування підтримуваних культур
var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("uk-UA"), 
    new CultureInfo("pl-PL")
};
```

### 2. Custom Middleware:
```csharp
// Middleware для визначення культури
app.UseCultureMiddleware();
app.UseRequestLocalization();
```

### 3. Сервіс локалізації:
```csharp
public class LocalizationService : ILocalizationService
{
    public string GetString(string key)
    {
        var localizedString = _localizer[key];
        return localizedString.ResourceNotFound ? $"[Missing: {key}]" : localizedString.Value;
    }
}
```

### 4. Використання в контролерах:
```csharp
[HttpGet]
public ActionResult<IEnumerable<ProductResponseDto>> GetProducts()
{
    var response = _products.Select(p => new ProductResponseDto
    {
        // ... інші поля
        Message = _localizationService.GetString("ProductName") + ": " + p.Name
    });
    return Ok(response);
}
```

## 💡 Приклади використання

### Отримання локалізованих повідомлень:
```csharp
// В контролері
var message = _localizationService.GetString("Welcome");
var errorMessage = _localizationService.GetString("ProductNotFound");
var currentCulture = _localizationService.GetCurrentCulture();
```

### Обробка помилок з локалізацією:
```csharp
if (product == null)
{
    return NotFound(new { 
        Message = _localizationService.GetString("ProductNotFound"),
        Culture = _localizationService.GetCurrentCulture()
    });
}
```

### Валідація з локалізованими повідомленнями:
```csharp
if (!ModelState.IsValid)
{
    return BadRequest(new { 
        Message = _localizationService.GetString("BadRequest"),
        Culture = _localizationService.GetCurrentCulture()
    });
}
```

## 📚 Навчальні завдання

### Завдання 1: Додавання нової мови
1. Створіть новий ресурсний файл `SharedResources.fr-FR.resx`
2. Додайте французькі переклади
3. Оновіть конфігурацію підтримуваних культур
4. Протестуйте нову мову

### Завдання 2: Розширення функціональності
1. Додайте новий контролер `CategoriesController`
2. Створіть відповідні моделі та DTOs
3. Реалізуйте CRUD операції з локалізацією
4. Додайте нові ресурсні ключі

### Завдання 3: Покращення middleware
1. Додайте логування зміни культури
2. Реалізуйте кешування культури
3. Додайте підтримку регіональних налаштувань

### Завдання 4: Клієнтська локалізація
1. Створіть простий HTML клієнт
2. Реалізуйте динамічну зміну мови
3. Додайте JavaScript для роботи з API

## 🔍 Корисні ресурси

- [Microsoft Docs: Globalization and localization](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/localization)
- [ASP.NET Core Localization](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/localization)
- [Resource files in .NET](https://docs.microsoft.com/en-us/dotnet/framework/resources/)

## 📝 Примітки для викладачів

Цей проєкт покриває наступні навчальні цілі:
- Розуміння принципів інтернаціоналізації (i18n) та локалізації (l10n)
- Робота з ресурсними файлами (.resx)
- Створення custom middleware в ASP.NET Core
- Dependency Injection та сервіси
- Обробка HTTP заголовків та cookies
- Тестування API з різними культурами

## 🤝 Внесок

Студенти можуть покращити проєкт:
- Додавання нових мов
- Покращення UI/UX
- Додавання тестів
- Оптимізація продуктивності
- Додавання документації
