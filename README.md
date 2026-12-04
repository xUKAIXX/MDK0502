# МДК 05.02 — Разработка кода информационных систем

Учебные материалы и выполненные практические работы по междисциплинарному курсу **«Разработка кода информационных систем»** (профессиональный модуль «Проектирование и разработка информационных систем»): C#, ASP.NET Core, Entity Framework Core, Web API, Identity.

## О курсе

Курс посвящён разработке информационных систем на платформе .NET: от основ языка C# и устройства ASP.NET Core до построения слоистых Web API, работы с данными через Entity Framework Core, аутентификации, интеграции программных модулей и конфигурирования приложения.

**Технологии:** C#, .NET 8, ASP.NET Core MVC, ASP.NET Core Web API, Entity Framework Core, SQLite, Swagger, ASP.NET Core Identity, HttpClient, Polly, Razor.

## Структура репозитория

```text
.
├── lectures/         # лекции — K01.pdf … K10.pdf
├── practical/        # методички практических работ — pr01.pdf … pr14.pdf
├── practical-works/  # ВЫПОЛНЕННЫЕ практики
│   ├── README.md
│   ├── RealEstateAgency.sln      # проект по варианту 3 «Агентство недвижимости»
│   ├── src/ tests/ docs/         # отчёты pr01.md … pr07.md
│   └── examples/                 # готовые примеры по методичкам
│       ├── BookList/             # ПР 1–2
│       ├── BookListEf/           # ПР 3
│       ├── BookListIdentity/     # ПР 7
│       ├── MyApp/                # ПР 12
│       ├── IntegrationLab/       # ПР 13
│       └── LibraryApp/           # ПР 14
└── README.md
```

- **K** — лекции (конспекты занятий);
- **pr** — методические указания к практическим работам;
- **practical-works** — готовые практики: проект по варианту 3 (`src/`, `tests/`, `docs/`) и примеры по методичкам (`examples/`).

## Лекции

| № | Тема | Файл | Страниц |
|:--:|------|------|--------:|
| 1 | Введение в разработку информационных систем на C# | [K01.pdf](lectures/K01.pdf) | 9 |
| 2 | Обзор платформы .NET и ASP.NET Core | [K02.pdf](lectures/K02.pdf) | 8 |
| 3 | Модели, контроллеры и маршрутизация | [K03.pdf](lectures/K03.pdf) | 9 |
| 4 | Представления и язык Razor | [K04.pdf](lectures/K04.pdf) | 6 |
| 5 | Entity Framework Core: работа с базой данных в ASP.NET Core MVC | [K05.pdf](lectures/K05.pdf) | 15 |
| 6 | Построение архитектуры проекта: решение, слои, внедрение зависимостей, конфигурация | [K06.pdf](lectures/K06.pdf) | 19 |
| 7 | Аутентификация и авторизация в ASP.NET Core | [K07.pdf](lectures/K07.pdf) | 8 |
| 8 | Виды, цели и уровни интеграции программных модулей | [K08.pdf](lectures/K08.pdf) | 11 |
| 9 | Выбор источников и применение данных, составление объектов данных (модели, DTO, EF Core) | [K09.pdf](lectures/K09.pdf) | 12 |
| 10 | Спецификация настроек типовой информационной системы | [K10.pdf](lectures/K10.pdf) | 12 |

Всего: 10 лекций, 109 страниц.

## Методички практических работ

| № | Тема | Файл | Страниц |
|:--:|------|------|--------:|
| 1 | Создание простого веб-приложения на ASP.NET Core MVC в Visual Studio 2022 | [pr01.pdf](practical/pr01.pdf) | 7 |
| 2 | Расширение MVC-приложения: редактирование, удаление, поиск и валидация | [pr02.pdf](practical/pr02.pdf) | 11 |
| 7 | Аутентификация и авторизация в ASP.NET Core MVC | [pr07.pdf](practical/pr07.pdf) | 44 |
| 12 | Разработка серверной части: ASP.NET Core Web API — слои, внедрение зависимостей, Swagger, конфигурация | [pr12.pdf](practical/pr12.pdf) | 14 |
| 13 | Интеграция с внешним API через HttpClient | [pr13.pdf](practical/pr13.pdf) | 5 |
| 14 | Данные, модели, DTO и репозитории | [pr14.pdf](practical/pr14.pdf) | 6 |

Всего: 6 методичек, 87 страниц.

## Выполненные практические работы

В репозитории два комплекта:

1. **Проект по варианту 3** («Агентство недвижимости») — последовательное приложение,
   в котором реализованы все темы курса: [practical-works/README.md](practical-works/README.md).
2. **Готовые примеры по методичкам** — `BookList`, `BookListIdentity`, `MyApp`,
   `IntegrationLab`, `LibraryApp`: [practical-works/examples/](practical-works/examples/).
   У каждого проекта свой README с отчётом и ответами на контрольные вопросы.

### Вариант 3 — агентство недвижимости

Для варианта 3 — **«Агентство недвижимости»** — подготовлен один последовательный проект, в котором реализованы все темы курса. Подробности, запуск и отчёты — в [practical-works/README.md](practical-works/README.md).

| Практика | Тема | Отчёт |
|:--:|------|-------|
| 1 | Простое MVC-приложение: каталог объектов недвижимости | [pr01.md](practical-works/docs/pr01.md) |
| 2 | CRUD, поиск, сортировка, валидация, пагинация | [pr02.md](practical-works/docs/pr02.md) |
| 3 | Entity Framework Core и локальная база SQLite | [pr03.md](practical-works/docs/pr03.md) |
| 4 | Модели, DTO и репозитории, слои приложения | [pr04.md](practical-works/docs/pr04.md) |
| 5 | Web API, внедрение зависимостей, Swagger, конфигурация | [pr05.md](practical-works/docs/pr05.md) |
| 6 | Интеграция с внешним API через HttpClient | [pr06.md](practical-works/docs/pr06.md) |
| 7 | Аутентификация, роли, клеймы и авторизация | [pr07.md](practical-works/docs/pr07.md) |

### Примеры по методичкам (готовые проекты)

| Практика | Проект | Что внутри |
|:--:|--------|------------|
| 1–2 | [BookList](practical-works/examples/BookList/) | MVC-каталог книг: CRUD, поиск, сортировка, валидация, пагинация |
| 3 | [BookListEf](practical-works/examples/BookListEf/) | BookList + EF Core: книги в SQLite вместо списка в памяти |
| 7 | [BookListIdentity](practical-works/examples/BookListIdentity/) | BookList + Identity: роли, клеймы, политика `OnlyAdults`, владельцы |
| 12 | [MyApp](practical-works/examples/MyApp/) | Web API: слои, DI, Swagger, `IOptions<T>` |
| 13 | [IntegrationLab](practical-works/examples/IntegrationLab/) | `HttpClient`, Polly, идемпотентность, интеграционные тесты |
| 14 | [LibraryApp](practical-works/examples/LibraryApp/) | EF Core, DTO, репозитории, «многие ко многим» |

### Быстрый запуск

```bash
cd practical-works
dotnet restore
dotnet run --project src/RealEstateAgency.Web
```

База SQLite создаётся автоматически. Тестовые аккаунты: `admin@agency.local` / `Admin123!`, `agent@agency.local` / `Agent123!`, `client@agency.local` / `Client123!`.

## Карта курса

| Блок | Лекции | Практика |
|------|--------|----------|
| Основы C#, .NET и ASP.NET Core | K01, K02 | — |
| MVC: модели, контроллеры, представления, Razor | K03, K04 | pr01, pr02 |
| Данные: EF Core, модели, DTO, репозитории | K05, K09 | pr03, pr04 |
| Архитектура и Web API | K06 | pr05 |
| Аутентификация и авторизация | K07 | pr07 |
| Интеграция модулей и внешних API | K08 | pr06 |
| Конфигурация и настройки приложения | K10 | — |

## Как пользоваться

1. Лекции (`K`) читайте по порядку — они выстроены от основ языка к архитектуре и интеграции.
2. Методички (`pr`) содержат цель, теорию и задания.
3. Готовый проект и отчёты по варианту 3 — в папке `practical-works`.

## Примечания

- Нумерация файлов методичек соответствует учебному плану: `K01…K10` — лекции, `pr01…pr14` — практические работы.
- В репозиторий включены все имеющиеся методички; практические работы № 3–6 и № 8–11 отдельными PDF не предоставлены.
- В выполненном проекте темы расставлены в логическом порядке: `pr01 → pr02 → pr03 → pr04 → pr05 → pr06 → pr07`; соответствие исходных файлов описано в `practical-works/README.md`.
- PDF-файлы сохранены в исходном виде.
