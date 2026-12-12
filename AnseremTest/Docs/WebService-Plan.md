# План: добавление веб-сервиса (ASP.NET Core Web API) к консольной реализации

> **Статус:** реализовано. Проект [`src/AnseremTest.Web`](../src/AnseremTest.Web) добавлен в
> решение, интеграционные тесты проходят. См. раздел «Веб-сервис» в [`README.md`](../README.md).

## 1. Цель

Дополнить существующее решение (консольное приложение + библиотека `AnseremTest.Core`)
реализацией **веб-сервиса на ASP.NET Core** (Web API на контроллерах). Веб-сервис должен
предоставлять ту же бизнес-логику заполнения и фильтрации поля **Copy**, что и консольное
приложение, но по HTTP.

Ключевой принцип — **переиспользование существующей библиотеки** `AnseremTest.Core`
(`CopyFilterService`, `ConfigLoader`, модели). Никакой дублирующей бизнес-логики: веб-слой
является только адаптером «HTTP ⇄ домен».

## 2. Архитектура и размещение

Добавляется один новый проект и расширяется проект тестов:

| Проект | Тип | Назначение |
|--------|-----|-----------|
| `src/AnseremTest.Web` | ASP.NET Core Web API (`net10.0`, контроллеры) | HTTP-адаптер над `CopyFilterService`, Swagger, загрузка конфигурации, DI |
| `tests/AnseremTest.Tests` | xUnit | Добавляются интеграционные тесты через `WebApplicationFactory` |

Ссылки между проектами:

```
AnseremTest.Web  ──references──▶  AnseremTest.Core
AnseremTest.Tests ─references──▶  AnseremTest.Core
                  ─references──▶  AnseremTest.Web   (для интеграционных тестов)
```

Целевой фреймворк — `net10.0` (как во всех остальных проектах), `ImplicitUsings` и
`Nullable` включены.

## 3. Структура нового проекта

```
src/AnseremTest.Web/
├── AnseremTest.Web.csproj
├── Program.cs                        // хост, DI, Swagger, маппинг контроллеров
├── Controllers/
│   └── CopyFilterController.cs       // POST /api/copy-filter
├── config.json                       // те же три списка правил (копируется в output)
├── appsettings.json                  // настройки хоста + путь к config.json
└── Properties/
    └── launchSettings.json           // профили запуска (Development, Swagger UI)
```

## 4. API

### `POST /api/copy-filter`

Принимает полное письмо, возвращает письмо с обработанным полем `Copy`.

**Запрос** (`application/json`):

```json
{
  "from": "sender@x.com",
  "to": "q.qweshnikov@batut.com; w.petrov@alfa.com;",
  "copy": "f.patit@buisness.com",
  "title": "Hi",
  "body": "Body"
}
```

**Ответ** `200 OK` (`application/json`):

```json
{
  "from": "sender@x.com",
  "to": "q.qweshnikov@batut.com; w.petrov@alfa.com;",
  "copy": "f.patit@buisness.com; v.vladislavovich@alfa.com;",
  "title": "Hi",
  "body": "Body"
}
```

Поведение:

- Поле `To` переформатируется в канонический вид, но состав адресов не меняется.
- Поле `Copy` заполняется/фильтруется согласно бизнес-правилам (см. README).
- Пустое тело запроса → `400 Bad Request` (стандартная валидация `[ApiController]`).

**Атрибуты контроллера:**

- `[ApiController]` — автоматическая валидация модели и `400` при невалидном теле.
- `[Route("api/copy-filter")]` — явный маршрут.
- `[HttpPost]` — приём POST.
- `[ProducesResponseType(typeof(Email), StatusCodes.Status200OK)]`,
  `[ProducesResponseType(StatusCodes.Status400BadRequest)]` — для корректной генерации OpenAPI.

Контроллер внедряет `CopyFilterService` через конструктор и вызывает `service.Apply(email)`.

## 5. Конфигурация и DI

- `CopyFilterService` — **потокобезопасен для чтения** (только `Dictionary`/`HashSet` для чтения),
  поэтому регистрируется как **singleton**.
- Загрузка правил выполняется один раз при старте через существующий `ConfigLoader.Load(path)`.

Путь к файлу правил определяется так (в `Program.cs`):

1. Значение настройки `CopyFilter:ConfigPath` (из `appsettings.json`, переменной окружения
   или аргумента командной строки), если задано;
2. иначе — `Path.Combine(ContentRootPath, "config.json")`.

Регистрация:

```csharp
var configPath = builder.Configuration["CopyFilter:ConfigPath"];
if (string.IsNullOrWhiteSpace(configPath))
    configPath = Path.Combine(builder.Environment.ContentRootPath, "config.json");

var config = ConfigLoader.Load(configPath);
builder.Services.AddSingleton(new CopyFilterService(config));
```

Ошибка загрузки/валидации конфигурации приводит к падению при старте с понятным сообщением
(как и в консольном приложении).

## 6. Swagger / OpenAPI

- Пакет `Swashbuckle.AspNetCore` (актуальная версия для `net10.0`, подбирается через
  `dotnet add package`).
- `builder.Services.AddEndpointsApiExplorer();`
- `builder.Services.AddSwaggerGen();`
- `app.UseSwagger(); app.UseSwaggerUI();` — UI доступен по `/swagger` (включён всегда для
  наглядности демонстрационного задания; при желании легко ограничить `IsDevelopment()`).

## 7. Тесты

В проект `tests/AnseremTest.Tests` добавляется:

- ссылка на проект `AnseremTest.Web`;
- пакет `Microsoft.AspNetCore.Mvc.Testing` (версия под рантайм `net10.0`).

Новый файл `tests/AnseremTest.Tests/CopyFilterApiTests.cs` с интеграционными тестами на базе
`WebApplicationFactory<Program>`:

1. `Example1` — домен подходит, исключений нет → адрес добавляется в `Copy`.
2. `Example2` — есть исключение → подстановка не выполняется.
3. `Example3` — есть исключение и адреса подстановки уже в `Copy` → они удаляются.
4. `Example4` — нет совпадений → ничего не меняется.
5. `DoesNotDuplicate_WhenSubstitutionAddressAlreadyInCopy` — нет дублирования.
6. `Returns400_WhenBodyIsEmpty` — пустое тело → `400`.

Для тестов `Program` делается доступным классу тестов (например, через
`public partial class Program { }` в конце `Program.cs` — стандартный приём для
`WebApplicationFactory`).

Тесты используют `config.json` из проекта веб-сервиса (через `ContentRootPath`,
который `WebApplicationFactory` выставляет на каталог проекта `AnseremTest.Web`).

## 8. Изменения в существующих файлах

| Файл | Изменение |
|------|-----------|
| `AnseremTest.sln` | Добавить проект `AnseremTest.Web` (`dotnet sln add`) |
| `tests/AnseremTest.Tests/AnseremTest.Tests.csproj` | Добавить `ProjectReference` на Web и пакет `Microsoft.AspNetCore.Mvc.Testing` |
| `README.md` | Добавить раздел «Веб-сервис»: структура, запуск, эндпоинт, пример `curl`, Swagger UI |
| `Docs/WebService-Plan.md` | Этот документ (план для ревью) |

Новые файлы:

- `src/AnseremTest.Web/AnseremTest.Web.csproj`
- `src/AnseremTest.Web/Program.cs`
- `src/AnseremTest.Web/Controllers/CopyFilterController.cs`
- `src/AnseremTest.Web/config.json`
- `src/AnseremTest.Web/appsettings.json`
- `src/AnseremTest.Web/Properties/launchSettings.json`
- `tests/AnseremTest.Tests/CopyFilterApiTests.cs`

## 9. Порядок выполнения

1. Создать проект `src/AnseremTest.Web` (Web API, контроллеры, `net10.0`).
2. Добавить `ProjectReference` на `AnseremTest.Core`.
3. Добавить пакет `Swashbuckle.AspNetCore`.
4. Написать `Program.cs` (DI, загрузка конфигурации, Swagger, маппинг контроллеров).
5. Реализовать `CopyFilterController`.
6. Добавить `config.json`, `appsettings.json`, `launchSettings.json`.
7. Добавить проект в решение (`dotnet sln add`).
8. Добавить ссылку на Web и пакет `Microsoft.AspNetCore.Mvc.Testing` в тестовый проект.
9. Написать интеграционные тесты `CopyFilterApiTests.cs`.
10. Собрать решение (`dotnet build`) и прогнать все тесты (`dotnet test`).
11. Обновить `README.md` (раздел про веб-сервис).

## 10. Запуск (после реализации)

```bash
# из корня решения
dotnet run --project src/AnseremTest.Web
```

- Swagger UI: `http://localhost:<port>/swagger`
- Эндпоинт: `POST http://localhost:<port>/api/copy-filter`

Пример `curl`:

```bash
curl -X POST http://localhost:5080/api/copy-filter \
  -H "Content-Type: application/json" \
  -d '{"to":"w.petrov@alfa.com","copy":"f.patit@buisness.com"}'
```

## 11. Что НЕ меняется

- Бизнес-логика в `AnseremTest.Core` (`CopyFilterService`, `ConfigLoader`, парсер/форматтер,
  модели) — **без изменений**.
- Консольное приложение `AnseremTest.Console` — **без изменений**.
- Существующие модульные тесты — **без изменений**.

## 12. Открытые вопросы (для ревью)

1. Нужно ли ограничивать Swagger UI только окружением `Development`?
2. Нужна ли аутентификация/авторизация у эндпоинта (для тестового задания — по умолчанию нет)?
3. Оставляем ли имя проекта `AnseremTest.Web` и маршрут `/api/copy-filter`?
