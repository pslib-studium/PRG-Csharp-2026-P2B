# Ukázkové kódy z hodin programování C# 2026

Tento repozitář obsahuje ukázkové kódy z hodin programování v jazyce C# pro třídu P2B. Materiály slouží k zopakování výkladu z hodin, lepšímu pochopení probíraných konstrukcí a k samostatnému studiu.

Každé téma je uloženo v samostatném projektu. Zdrojový kód obsahuje komentované příklady a u vybraných lekcí je doplněn podrobnějším souborem `README.md`.

## Požadavky

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/cs/vs/) s nainstalovanou podporou pro vývoj desktopových aplikací v .NET
- Git pro stažení a aktualizaci repozitáře

Projekt lze otevřít také v jiném editoru s podporou C# a spouštět pomocí příkazů `dotnet`.

## Stažení repozitáře

```bash
git clone https://github.com/pslib-studium/PRG-Csharp-2026-P2B.git
cd PRG-Csharp-2026-P2B
```

## Otevření a spuštění ve Visual Studiu

1. Otevřete soubor `PRG-2026.sln`.
2. V okně **Solution Explorer** vyberte projekt, který chcete spustit.
3. Nastavte jej jako spouštěný projekt pomocí **Set as Startup Project**.
4. Program spusťte klávesou `F5`, případně bez ladění kombinací `Ctrl+F5`.

## Sestavení a spuštění z příkazové řádky

Celé řešení sestavíte příkazem:

```bash
dotnet build PRG-2026.sln
```

První lekci spustíte příkazem:

```bash
dotnet run --project 01-zaklady/01-zaklady.csproj
```

## Přehled lekcí

| Lekce | Téma | Obsah |
|---|---|---|
| [01 – Základy](01-zaklady/README.md) | Základní konstrukce C# | Proměnné, konzole, převody, podmínky, cykly, pole a číselné typy |
| [02 – Operátory](02-operatory/README.md) | Operátory v C# | Aritmetické, bitové, porovnávací a logické operátory, priorita a nullable typy |
| [03 – Podprogramy](03-podprogramy/README.md) | Podprogramy v C# | Parametry a návratové hodnoty, výchozí hodnoty parametrů, `return`, předávání hodnotou, `ref` a `out` |
| [04 – Pole](04-pole/README.md) | Pole v C# | Vytvoření a inicializace, přístup k prvkům, procházení pole, dvourozměrná a zubatá pole, hodnotový a referenční typ |
| [05 – Manipulace s polem](05-manipulaceSPolem/README.md) | Operace s poli v C# | Třída `Array`, otočení, kopírování, vyplnění, řazení a vyhledávání, změna velikosti, pole jako parametr funkce |
| [06 – Výjimky](06-vyjimky/README.md) | Výjimky a nullable typy v C# | Hodnota `null`, nullable typy, `try`, `catch`, `throw`, `finally` a kontrola argumentů |
| [07 – Třída](07-trida/README.md) | Třídy a objekty v C# | Třída, atributy, vlastnosti, konstruktor, metody a modifikace pole |
| [08 – Statika](08-statika/README.md) | Statické členy v C# | Statické třídy, metody a pole, sdílený stav a rozdíly oproti instančním členům |
| [09 – Dědičnost](09-dedicnost/README.md) | Dědičnost tříd v C# | Základní třída `Person`, odvozené třídy `Student` a `Teacher`, modifikátor `protected` a volání konstruktoru pomocí `base` |
| [10 – Polymorfismus](10-polymorfismus/README.md) | Přepisování a polymorfní volání metod | `virtual` a `override`, přepsání `ToString()` a polymorfní výpočet platu zaměstnance a manažera |
| [11 – Rozhraní](11-Interface/README.md) | Rozhraní v C# | Implementace `IReadable` a `IMedium` ve třídách `Book` a `Magazine`, čtení přes společné rozhraní `IReadable` |

Další projekty a odkazy budou přibývat postupně podle probírané látky.

## Jak s materiály pracovat

1. Nejdříve si přečtěte README příslušné lekce.
2. Otevřete zdrojový soubor `Program.cs` a projděte jednotlivé komentované části.
3. Program spusťte a sledujte, jak se výstup mění podle zadaných hodnot.
4. Zkuste měnit jednotlivé hodnoty a podmínky a před spuštěním odhadnout výsledek.

## Další doporučené výukové materiály

### Kniha

- **Bory, Pavel:** *C# bez předchozích znalostí*, Computer Press

### Oficiální dokumentace

- [Dokumentace k jazyku C# – Microsoft Learn](https://learn.microsoft.com/cs-cz/dotnet/csharp/)
- [Interaktivní úvod do C# – Microsoft Learn](https://learn.microsoft.com/cs-cz/dotnet/csharp/tour-of-csharp/tutorials/)
- [.NET API browser](https://learn.microsoft.com/cs-cz/dotnet/api/)

### Další online kurzy

- [Online kurzy programování C#.NET – ITnetwork.cz](https://www.itnetwork.cz/csharp)
- [C# Tutorial – W3Schools](https://www.w3schools.com/cs/)
- [Learn C# – Codecademy](https://www.codecademy.com/learn/learn-c-sharp)

## Licence

Podmínky použití jsou uvedeny v souboru [LICENSE](LICENSE).
