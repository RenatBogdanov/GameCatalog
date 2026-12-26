# GameCatalog

[![.NET CI](https://github.com/RenatBogdanov/GameCatalog/actions/workflows/dotnet.yml/badge.svg?branch=master)](https://github.com/RenatBogdanov/GameCatalog/actions/workflows/dotnet.yml)

Учебное веб-приложение на ASP.NET Core MVC для ведения каталога видеоигр.

## Стек

- **C# / .NET 10 LTS**
- **ASP.NET Core MVC** и Razor Views
- **Entity Framework Core 10**
- **SQLite**
- **Data Annotations** для валидации моделей

## Возможности

- Просмотр списка игр и страницы с подробностями.
- Создание, редактирование и удаление записей.
- Поиск по названию игры.
- Фильтрация по жанру.
- Серверная валидация полей: обязательные значения, ограничения длины и диапазоны числовых значений.
- Набор unit-тестов для проверки правил валидации модели игры.
- Работа с SQLite через Entity Framework Core и миграции схемы базы данных.
- Автоматическое применение миграций и добавление демонстрационных записей при первом запуске пустой базы.

## Структура проекта

| Каталог | Назначение |
| --- | --- |
| `Controllers` | MVC-контроллеры |
| `Data` | Контекст Entity Framework Core |
| `Models` | Сущности и правила валидации |
| `Migrations` | Миграции базы данных |
| `Views` | Razor-представления |
| `GameCatalog.Tests` | Unit-тесты валидации модели |

## Запуск

Требуется установленный **.NET 10 SDK**.

```bash
git clone https://github.com/RenatBogdanov/GameCatalog.git
cd GameCatalog
dotnet restore
dotnet run
```

Строка подключения к SQLite находится в `appsettings.json`. Файл `games.db` создаётся рядом с приложением и не хранится в Git. При запуске применяются миграции и, если каталог пуст, добавляются демонстрационные записи.

## Тесты и сборка

Запустить тесты:

```bash
dotnet test GameCatalog.sln --configuration Release
```

Собрать приложение и тестовый проект:

```bash
dotnet build GameCatalog.sln --configuration Release
```

GitHub Actions автоматически восстанавливает зависимости и запускает тесты при push и pull request в ветку `master`.

## Возможные следующие улучшения

- Добавить integration-тесты для сценариев работы с SQLite и MVC-контроллерами.
- Вынести логику работы с каталогом в отдельный сервис.
- Добавить сортировку, постраничную навигацию и REST API.
