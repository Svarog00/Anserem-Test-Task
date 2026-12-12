# AnseremTest — заполнение и фильтрация поля Copy

Решение тестового задания в компанию **Anserem** на должность «Разработчик .NET & JS».

Задание описано в [`Docs/Description.md`](Docs/Description.md). Кратко: письмо состоит из
текстовых полей **From, To, Copy, BlindCopy, Title, Body**. Требуется реализовать функционал
заполнения и фильтрации поля **Copy** на основе трёх списков: домены, адреса для подстановки
и адреса-исключения.

## Структура решения

| Проект | Назначение |
|--------|-----------|
| `src/AnseremTest.Core` | Чистая библиотека: модели, парсер/форматтер адресов и бизнес-логика фильтрации. Без ввода-вывода, полностью покрыта тестами. |
| `src/AnseremTest.Console` | Консольное приложение: загружает `config.json`, читает поля `To`/`Copy` из stdin, печатает результат. |
| `src/AnseremTest.Web` | Веб-сервис (ASP.NET Core Web API): эндпоинт `POST /api/copy-filter`, Swagger UI, загружает ту же конфигурацию правил. |
| `tests/AnseremTest.Tests` | Модульные и интеграционные тесты (xUnit + `WebApplicationFactory`). |

## Бизнес-правила

Логика применяется в следующем порядке (см. [`CopyFilterService`](src/AnseremTest.Core/CopyFilterService.cs)):

1. **Ветка исключений.** Если хотя бы один адрес в `To` или `Copy` совпадает с адресом из
   списка исключений, подстановка **не** выполняется. При этом из `Copy` удаляются все адреса,
   которые присутствуют в списках адресов для подстановки (если они там были).
2. **Ветка подстановки.** Иначе для каждого домена, присутствующего в `To` или `Copy` и
   имеющего правило подстановки, адреса из правила добавляются в `Copy`. Адрес не добавляется,
   если он уже есть в `To` или `Copy` (без дублирования).

Сопоставление доменов и адресов-исключений выполняется **без учёта регистра**. Поле `To` не
меняется по составу адресов; оба поля на выходе приводятся к каноническому формату.

## Формат полей

- Один адрес — записывается «как есть», без разделителей и лишних знаков: `user@domain.com`.
- Список адресов — разделитель `"; "`, с завершающей `;`: `a@x.com; b@y.com; c@z.com;`.

## Конфигурация

Три списка задаются в JSON-файле ([`config.json`](src/AnseremTest.Console/config.json)):

```json
{
  "domainRules": [
    { "domain": "tbank.ru", "addresses": [ "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru" ] },
    { "domain": "alfa.com", "addresses": [ "v.vladislavovich@alfa.com" ] },
    { "domain": "vtb.ru", "addresses": [ "a.aleksandrov@vtb.ru" ] }
  ],
  "exceptions": [
    { "domain": "tbank.ru", "addresses": [ "i.ivanov@tbank.ru" ] },
    { "domain": "acl.com", "addresses": [ "t.kogni@acl.com" ] }
  ]
}
```

- `domainRules` — «Список доменов» вместе со «Списком адресов для подстановки» (`domain` + `addresses`).
- `exceptions` — «Список исключений» в том же формате «домен: адрес» (`domain` + `addresses`).

Конфигурация загружается и валидируется классом [`ConfigLoader`](src/AnseremTest.Core/ConfigLoader.cs).

## Запуск

```bash
dotnet run --project src/AnseremTest.Console
```

Приложение интерактивно запросит поля:

```
To: q.qweshnikov@batut.com; w.petrov@alfa.com;
Copy: f.patit@buisness.com
To: q.qweshnikov@batut.com; w.petrov@alfa.com;
Copy: f.patit@buisness.com; v.vladislavovich@alfa.com;
```

Путь к конфигурации можно указать аргументом:

```bash
dotnet run --project src/AnseremTest.Console -- ./src/AnseremTest.Console/config.json
```

Если стандартный ввод перенаправлен (pipe), приглашения не выводятся и читаются две строки —
`To` и `Copy`:

```bash
echo "w.petrov@alfa.com" > input.txt
echo "f.patit@buisness.com" >> input.txt
dotnet run --project src/AnseremTest.Console < input.txt
```

## Веб-сервис

Дополнительно к консольному приложению реализован веб-сервис на **ASP.NET Core Web API**
(проект [`src/AnseremTest.Web`](src/AnseremTest.Web)). Он использует ту же библиотеку
[`AnseremTest.Core`](src/AnseremTest.Core) и ту же бизнес-логику, что и консольное приложение —
дублирования правил нет. Веб-слой — тонкий адаптер «HTTP ⇄ домен».

### Запуск

```bash
dotnet run --project src/AnseremTest.Web
```

- Swagger UI: `http://localhost:5096/swagger`
- Эндпоинт: `POST http://localhost:5096/api/copy-filter`

### Эндпоинт `POST /api/copy-filter`

Принимает письмо в формате JSON (поля [`Email`](src/AnseremTest.Core/Models/Email.cs)) и
возвращает письмо с обработанным полем `Copy`. Поле `To` переформатируется, но состав его
адресов не меняется. Пустое или невалидное тело запроса возвращает `400 Bad Request`.

Пример запроса (первый пример из задания):

```bash
curl -X POST http://localhost:5096/api/copy-filter \
  -H "Content-Type: application/json" \
  -d '{"to":"q.qweshnikov@batut.com; w.petrov@alfa.com;","copy":"f.patit@buisness.com"}'
```

Ответ:

```json
{
  "from": null,
  "to": "q.qweshnikov@batut.com; w.petrov@alfa.com;",
  "copy": "f.patit@buisness.com; v.vladislavovich@alfa.com;",
  "title": null,
  "body": null
}
```

Правила подстановки и исключений берутся из [`config.json`](src/AnseremTest.Web/config.json).
Путь к файлу можно переопределить настройкой `CopyFilter:ConfigPath` (в `appsettings.json`,
переменной окружения или аргументом командной строки). Файл правил загружается один раз при
старте приложения, а [`CopyFilterService`](src/AnseremTest.Core/CopyFilterService.cs) регистрируется
как singleton.

## Тесты

```bash
dotnet test
```

Покрыты все четыре примера из задания, а также крайние случаи: дубликаты в `To`/`Copy`,
пустые поля, форматирование одиночного адреса и списка, несколько подходящих доменов,
регистронезависимость доменов и исключений, валидация конфигурации.

## Примеры из задания

| Сценарий | Результат по `Copy` |
|----------|---------------------|
| Домен подходит, исключений нет | добавляется `v.vladislavovich@alfa.com` |
| Есть исключение | подстановка не выполняется |
| Есть исключение и адреса подстановки уже в `Copy` | адреса подстановки удаляются |
| Нет доменов и исключений | ничего не меняется |
