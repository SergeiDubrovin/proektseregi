# Pis1laba

### Консольное приложение для учёта поступлений товаров и складских объектов.

Проект расположен в каталоге [`Pis1laba`](Pis1laba/).

[![Последний релиз](https://img.shields.io/github/v/release/SergeiDubrovin/proektseregi?display_name=tag&sort=semver)](https://github.com/SergeiDubrovin/proektseregi/releases/latest)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)

## Возможности

* добавление поступления товара с информацией о поставщике и складе;
* просмотр списка поступлений с итоговой суммой;
* полиморфный вывод всех объектов склада (поставщики и склады);
* размещение товара на складе с проверкой свободного места;
* завершение работы через меню;
* автоматическая сборка релизов для Windows, Linux и macOS.

## Установка

Готовые сборки лежат на странице [Releases](https://github.com/SergeiDubrovin/proektseregi/releases/latest). В каждом релизе 12 архивов: 6 платформ × 2 варианта. Скачайте только нужный.

### Без .NET — всё уже внутри

| Система | Архитектура | Файл |
| --- | --- | --- |
| Windows | x64 | `Pis1laba-v1.0.0-windows-x64-standalone.zip` |
| Windows | arm64 | `Pis1laba-v1.0.0-windows-arm64-standalone.zip` |
| Linux | x64 | `Pis1laba-v1.0.0-linux-x64-standalone.zip` |
| Linux | arm64 | `Pis1laba-v1.0.0-linux-arm64-standalone.zip` |
| macOS | Apple Silicon | `Pis1laba-v1.0.0-macos-apple-silicon-standalone.zip` |
| macOS | Intel | `Pis1laba-v1.0.0-macos-intel-standalone.zip` |

### С .NET Runtime 10

| Система | Архитектура | Файл |
| --- | --- | --- |
| Windows | x64 | `Pis1laba-v1.0.0-windows-x64-requires-dotnet.zip` |
| Windows | arm64 | `Pis1laba-v1.0.0-windows-arm64-requires-dotnet.zip` |
| Linux | x64 | `Pis1laba-v1.0.0-linux-x64-requires-dotnet.zip` |
| Linux | arm64 | `Pis1laba-v1.0.0-linux-arm64-requires-dotnet.zip` |
| macOS | Apple Silicon | `Pis1laba-v1.0.0-macos-apple-silicon-requires-dotnet.zip` |
| macOS | Intel | `Pis1laba-v1.0.0-macos-intel-requires-dotnet.zip` |

* **`standalone`** — ничего устанавливать не нужно, все зависимости уже в архиве.
* **`requires-dotnet`** — лёгкий вариант, требует установленный [.NET Runtime 10.0](https://dotnet.microsoft.com/download/dotnet/10.0).

### Запуск

1. Распакуйте архив.
2. Запустите `Pis1laba.exe` (Windows) или `Pis1laba` (macOS/Linux).

На Linux при необходимости сделайте файл исполняемым:

```bash
chmod +x ./Pis1laba
./Pis1laba
```

Если macOS блокирует запуск: откройте **Системные настройки → Конфиденциальность и безопасность** и нажмите **«Всё равно открыть»**.

Если Windows показывает предупреждение SmartScreen, нажмите «Подробнее» → «Выполнить в любом случае».

## Использование

После запуска откроется меню:

1. **Добавить объект** — ввести поступление в формате, описанном ниже.
2. **Список поступлений** — показать все добавленные поступления.
3. **Объекты склада** — вывести поставщиков и склады.
4. **Разместить на складе** — выбрать номер поступления и занять место на складе.
5. **Выход** — завершить работу.

### Формат ввода

Поля разделяются точкой с запятой, всего их 10:

```text
дата;товар;кол-во;цена;поставщик;страна;рейтинг;склад;адрес;вместимость
```

Пример:

```text
2024.05.10;Молоко;100;59.90;Молочный мир;Россия;8;Главный склад;ул. Ленина 1;5000
```

* `дата` — дата поступления в формате `гггг.мм.дд`;
* `товар` — название товара;
* `кол-во` — целое количество;
* `цена` — цена за единицу (в качестве разделителя используется точка);
* `поставщик` и `страна` — данные поставщика;
* `рейтинг` — оценка поставщика (например, от 1 до 10);
* `склад` и `адрес` — название склада и его адрес;
* `вместимость` — целое число мест на складе.

Данные хранятся в памяти: после завершения программы введённые поступления не сохраняются.

## Сборка и запуск из исходников

### Требования

* [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0) или новее

```bash
git clone https://github.com/SergeiDubrovin/proektseregi.git
cd proektseregi
dotnet build Pis1laba/Pis1laba.slnx -c Release
dotnet run --project Pis1laba/Pis1laba/Pis1laba.csproj -c Release
```

## Тесты

```bash
dotnet test Pis1laba/Pis1laba.Tests/Pis1laba.Tests.csproj -c Release
```

## Структура проекта

| Файл | Назначение |
| --- | --- |
| `Pis1laba/Pis1laba.slnx` | Решение с приложением и тестами |
| `Program2.cs` | Точка входа и обработчики команд меню |
| `Menu.cs`, `MenuItem.cs` | Меню и его пункты |
| `ProductReceipt.cs` | Поступление товара и разбор входной строки |
| `StockItem.cs` | Базовый абстрактный класс объекта склада |
| `Supplier.cs` | Поставщик |
| `Warehouse.cs` | Склад и учёт занятого места |
| `Pis1laba.Tests` | Тесты xUnit |

## Релиз

Релиз создаётся автоматически: workflow [`.github/workflows/release.yml`](.github/workflows/release.yml) собирает 12 архивов для Windows (x64/arm64), Linux (x64/arm64) и macOS Apple Silicon/Intel (с .NET внутри и без него) и публикует GitHub Release.

Чтобы выпустить новую версию, поставьте тег и отправьте его на GitHub:

```bash
git tag v1.0.0
git push origin v1.0.0
```

Ручная публикация одного архива:

```bash
dotnet publish Pis1laba/Pis1laba/Pis1laba.csproj -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish
```
