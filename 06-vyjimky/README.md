# 06 – Výjimky v C#

Tento projekt obsahuje ukázky práce s hodnotou `null`, nullable typy a výjimkami v jazyce C#. Všechny příklady z hodiny najdete v souboru [`Program.cs`](Program.cs).

[Zpět na přehled repozitáře](../README.md)

## 1. Hodnota `null` a pole

Pole je **referenční typ**. Proměnná může odkazovat na vytvořené pole, nebo obsahovat `null` – v takovém případě neodkazuje na žádné pole.

```csharp
int[]? pole = new int[5]; // existuje pole s pěti nulami
pole = null;            // proměnná už neodkazuje na pole
```

`null` není totéž co prázdné pole. Prázdné pole existuje a má `Length` rovno `0`. Při čtení `pole.Length`, pokud je `pole` rovno `null`, vznikne `NullReferenceException`.

Zápis `int[]?` vyjadřuje, že **samotná proměnná s odkazem na pole může být `null`**. V projektu je zapnutá kontrola nullable referencí. Přiřazení `null` do `int[]`, které je pro ukázku v `Program.cs`, proto vyvolá upozornění překladače. V tomto příkladu používáme `int[]?`, aby deklarace odpovídala zamýšlenému použití.

## 2. Nullable hodnotové typy

Běžný `int` nemůže obsahovat `null`. Pokud potřebujeme vyjádřit, že číselná hodnota chybí, použijeme **nullable hodnotový typ** `int?`.

```csharp
// int cislo = null; // chyba při překladu
int? c = null;      // v pořádku

Console.WriteLine(c.HasValue); // False
c = 10;
Console.WriteLine(c.HasValue); // True
Console.WriteLine(c.Value);    // 10
```

- `HasValue` zjistí, zda je uložená hodnota, a vrátí `true` nebo `false`.
- `Value` vrátí uloženou hodnotu. Pokud je proměnná `null`, přístup k `Value` vyvolá `InvalidOperationException`.

Pole může obsahovat nullable prvky:

```csharp
int?[] poleSNull = { 5, 10, null };

foreach (int? prvek in poleSNull)
{
    if (prvek.HasValue)
    {
        Console.WriteLine(prvek.Value); // vypíše 5 a 10
    }
}
```

Pozice otazníku určuje, co smí být `null`:

| Zápis | Význam |
|---|---|
| `int[]` | pole běžných celých čísel, odkaz nemá být `null` |
| `int[]?` | odkaz na pole může být `null`, prvky jsou běžné `int` |
| `int?[]` | prvky mohou být `null`, odkaz na pole nemá být `null` |
| `int?[]?` | `null` může být odkaz na pole i jeho jednotlivé prvky |

U referenčních typů je `?` informace pro kontrolu překladačem. Samo o sobě nezabrání chybě za běhu. U hodnotového typu `int?` jde o typ, který skutečně umožňuje uložit číslo i chybějící hodnotu.

## 3. Co je výjimka

**Výjimka** oznamuje chybu za běhu programu. Přeruší běžné provádění příkazů a program hledá odpovídající blok `catch`. Pokud jej nenajde ani u volajících podprogramů, neošetřená výjimka v této konzolové aplikaci ukončí program.

| Výjimka | Příklad příčiny |
|---|---|
| `DivideByZeroException` | celočíselné dělení nulou |
| `NullReferenceException` | přístup k členu objektu přes odkaz `null` |
| `IndexOutOfRangeException` | přístup k prvku mimo rozsah pole |
| `ArgumentNullException` | podprogram odmítne argument s hodnotou `null` |
| `ArgumentOutOfRangeException` | podprogram odmítne argument mimo povolený rozsah |

Chyba při překladu a výjimka nejsou totéž. Například `int c = null;` se nepřeloží, zatímco dělení proměnnou typu `int`, která má hodnotu `0`, vyvolá výjimku až za běhu.

## 4. Zachycení výjimky pomocí `try` a `catch`

Do bloku `try` zapisujeme operaci, při které může vzniknout výjimka. Blok `catch` určuje, jak na daný typ výjimky zareagujeme.

```csharp
int a = 10;
int b = 0;

try
{
    int vysledek = a / b;
    Console.WriteLine(vysledek); // při dělení nulou se neprovede
}
catch (DivideByZeroException ex)
{
    Console.WriteLine("Chyba: Nelze dělit nulou.");
    Console.WriteLine($"Detail chyby: {ex.Message}");
}

Console.WriteLine("Program pokračuje.");
```

Při výjimce se zbývající příkazy v `try` přeskočí. Po úspěšném zpracování v `catch` program pokračuje za celou konstrukcí. K chybnému příkazu se automaticky nevrací.

Proměnná `ex` obsahuje objekt výjimky. Vlastnost `Message` poskytuje popis chyby; přesné znění může záviset na jazyce prostředí.

Ukázka používá `int`. Dělení typů `double` a `float` nulou se chová jinak – může vrátit nekonečno nebo `NaN` místo `DivideByZeroException`.

## 5. Vyvolání výjimky pomocí `throw`

Výjimku můžeme vyvolat také sami, pokud podprogram dostane neplatné argumenty. Klíčové slovo `throw` přeruší jeho provádění a předá chybu volajícímu.

Funkce `printValAtIndex` v projektu kontroluje pole a index před čtením prvku. Následující zápis zachovává její kontroly a doplňuje nullable parametr a přesnější vytvoření `ArgumentNullException`:

```csharp
void printValAtIndex(int[]? pole, int index)
{
    if (pole == null)
    {
        throw new ArgumentNullException(nameof(pole), "Pole nesmí být null.");
    }

    if (index < 0)
    {
        throw new ArgumentOutOfRangeException(nameof(index),
            "Chyba: Index nemůže být záporný.");
    }

    if (index >= pole.Length)
    {
        throw new IndexOutOfRangeException("Chyba: Index je mimo rozsah pole.");
    }

    Console.WriteLine($"Hodnota na indexu {index}: {pole[index]}");
}
```

`nameof(pole)` vrátí text `"pole"`. U `ArgumentNullException` je první argument **název parametru**, druhý vlastní zpráva. Jednoargumentový zápis v `Program.cs` předává text jako název parametru, nikoli jako vlastní zprávu.

Kontrola `null` musí předcházet použití `pole.Length`. Po provedení `throw` se další příkazy funkce neprovedou.

## 6. Více bloků `catch` a jejich pořadí

Různé chyby můžeme zpracovat různě. **Konkrétní typy výjimek zapisujeme před obecnější typy.** Typ `Exception` je společným předkem uvedených výjimek, proto jeho `catch` patří až nakonec.

```csharp
int[] cisla = { 10, 20, 30, 40, 50 };

try
{
    printValAtIndex(cisla, -1);
    Console.WriteLine("Volání proběhlo bez chyby.");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Neplatný argument: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Jiná chyba: {ex.Message}");
}
finally
{
    Console.WriteLine("Konec pokusu o výpis prvku.");
}
```

Pro jednu výjimku se provede jen **první odpovídající** blok `catch`. Při indexu `-1` tedy proběhne `catch (ArgumentOutOfRangeException ex)` a obecný `catch` se přeskočí.

Pokud bychom dali `catch (Exception ex)` na první místo, konkrétní `catch` za ním by byl nedosažitelný a překladač by ohlásil chybu.

Obecný `catch` je zde pro ukázku. Při běžném programování zachytáváme především výjimky, na které umíme smysluplně reagovat; pouhé skrytí chyby ji neopraví.

## 7. Blok `finally`

Blok `finally` se při běžném opouštění konstrukce provede, ať už výjimka vznikla, nebo ne. Provede se také při předávání nezachycené výjimky volajícímu. Slouží například k uvolnění prostředků; zde pouze vypisuje zprávu.

| Průběh | Pořadí provádění |
|---|---|
| bez výjimky | celý `try` → `finally` → další příkazy |
| zachycená výjimka | část `try` po chybu → odpovídající `catch` → `finally` → další příkazy |
| nezachycená výjimka | část `try` po chybu → `finally` → předání výjimky volajícímu |

`finally` samo výjimku nezachytává. Jeho provedení také nelze zaručit při násilném ukončení procesu nebo pádu prostředí.

## 8. Co si vyzkoušet

Ve druhém bloku `try` v `Program.cs` měňte argumenty volání `printValAtIndex`. Před každým spuštěním odhadněte výsledek:

| Volání | Výsledek v aktuálním programu |
|---|---|
| `printValAtIndex(cisla, 0)` | vypíše `10`, poté pokračuje zbytek `try` |
| `printValAtIndex(cisla, 4)` | vypíše `50` |
| `printValAtIndex(cisla, -1)` | `ArgumentOutOfRangeException`, první `catch` |
| `printValAtIndex(cisla, cisla.Length)` | `IndexOutOfRangeException`, obecný `catch` |
| `printValAtIndex(null, 0)` | `ArgumentNullException`, obecný `catch`; původní parametr `int[]` navíc způsobí upozornění překladače |

Při každé z těchto variant se provede `finally`. Při výjimce se přeskočí výpis za voláním funkce uvnitř `try`.

Zkuste také v prvním příkladu změnit dělitele `b` na `2`. Který blok se tentokrát přeskočí? Proč by nebylo vhodné spoléhat na výjimku při každé běžné kontrole, zda je dělitel nulový?

## Spuštění projektu

Ve Visual Studiu otevřete řešení `PRG-2026.sln`, nastavte projekt `06-vyjimky` jako spouštěný a použijte `F5` nebo `Ctrl+F5`. Pokud ladicí program zastaví přímo u vyvolání výjimky, pokračujte klávesou `F5`, aby se provedl odpovídající `catch`.

Z příkazové řádky můžete projekt spustit takto:

```bash
dotnet run --project 06-vyjimky/06-vyjimky.csproj
```

## Shrnutí

- `null` vyjadřuje chybějící odkaz nebo chybějící hodnotu nullable typu.
- `int?` umožňuje uložit číslo i `null`; `HasValue` zjistí, zda hodnota existuje.
- `int[]?` a `int?[]` mají rozdílný význam: nullable odkaz na pole a nullable prvky pole.
- Výjimka přeruší běžný tok programu; zbývající příkazy v daném `try` se přeskočí.
- `try` obsahuje hlídaný kód, `catch` zpracovává odpovídající výjimku.
- Konkrétní bloky `catch` patří před obecný `catch (Exception ex)`.
- `throw` vyvolá výjimku, například při neplatném argumentu podprogramu.
- `finally` slouží ke společnému dokončení a úklidu při opouštění konstrukce.
