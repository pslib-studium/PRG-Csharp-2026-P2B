# 08 – Statika v C#

Tento projekt ukazuje rozdíl mezi statickými a instančními členy. Najdete zde statickou třídu s číselnými funkcemi i třídu `Student` se statickými metodami a sdíleným čítačem studentů. Příklady jsou v souboru [`Program.cs`](Program.cs), statické funkce v [`MyNumericsFunctions.cs`](MyNumericsFunctions.cs) a třída studenta v [`Student.cs`](Student.cs).

[Zpět na přehled repozitáře](../README.md)

## 1. Statické a instanční členy

Člen bez klíčového slova `static` patří konkrétní instanci třídy. K jeho použití potřebujeme vytvořit objekt:

```csharp
Student karel = new Student("Karel", 16);
karel.PrintInfo();
```

Statický člen patří samotné třídě, ne jednotlivým objektům. Voláme ho přes název třídy:

```csharp
Student.IsValidAge(18);
Console.WriteLine(Student.StudentsCount());
```

Statickou metodu proto nevoláme přes objekt, například `karel.StudentsCount()`. Metoda `PrintInfo` je naopak instanční a voláme ji na konkrétním studentovi.

## 2. Statické metody

Statickou metodu můžeme zavolat bez vytváření objektu. Příkladem z knihovny .NET jsou metody třídy `Math`:

```csharp
Console.WriteLine(Math.Abs(-100)); // absolutní hodnota: 100
double odmocnina = Math.Sqrt(100); // druhá odmocnina: 10
```

Projekt obsahuje vlastní statickou třídu `MyNumericsFunctions` s metodami pro výpočet průměru:

```csharp
double prumerZeDvou = MyNumericsFunctions.Avevage(10, 20);
Console.WriteLine(prumerZeDvou); // 15
```

Metoda `Avevage` přijímá dvě čísla. Její název je v projektu zapsán právě takto. Metoda `Average` přijímá pole čísel a vrací jejich aritmetický průměr:

```csharp
double[] hodnoty = { 1, 5, 25.5, 100, 84 };
double prumer = MyNumericsFunctions.Average(hodnoty);
Console.WriteLine(prumer);
```

Metoda `Average` vyvolá `ArgumentException`, pokud je předané pole `null` nebo prázdné, protože v těchto případech nelze průměr spočítat.

## 3. Statická třída

Třída `MyNumericsFunctions` je označena klíčovým slovem `static`:

```csharp
public static class MyNumericsFunctions
{
    public static double Avevage(double x, double y)
    {
        return (x + y) / 2;
    }
}
```

Statická třída slouží pro sdružení funkcí, které nepotřebují vlastní stav objektu. Nelze z ní vytvořit instanci pomocí `new`:

```csharp
// new MyNumericsFunctions(); // chyba – statická třída nemá instance
```

Členy statické třídy jsou také statické. Volají se tedy přes název třídy, například `MyNumericsFunctions.Avevage(10, 20)`.

## 4. Statické pole a sdílený stav

Třída `Student` obsahuje statické pole `_studentCount`:

```csharp
private static int _studentCount = 0;
```

Pole není uloženo zvlášť v každém objektu. Všechny instance třídy `Student` sdílejí jednu společnou hodnotu. Konstruktor při vytvoření studenta čítač zvýší a statická metoda `StudentsCount` jeho hodnotu vrátí:

```csharp
Student karel = new Student("Karel", 16);
Student adam = new Student("Adam", 17);

Console.WriteLine(Student.StudentsCount()); // 2
```

Čítač tak počítá, kolikrát byl zavolán konstruktor; v tomto projektu se při odstranění objektu nesnižuje.

## 5. Statická metoda ve třídě s instancemi

Třída `Student` jako celek není statická. Můžeme vytvářet její objekty a používat jejich instanční vlastnosti a metody:

```csharp
Student karel = new Student("Karel", 16);
karel.PrintInfo();
```

Zároveň obsahuje statickou metodu `IsValidAge`, která nepotřebuje konkrétního studenta. Ověří, zda věk leží v rozsahu od 0 do 100 včetně:

```csharp
bool platnyVek = Student.IsValidAge(18); // true
bool neplatnyVek = Student.IsValidAge(120); // false
```

Statická metoda nemá přístup k instančním členům konkrétního objektu, protože není volána pro žádnou konkrétní instanci. Může pracovat se statickými členy třídy nebo s hodnotami předanými jako parametry.

V aktuálním konstruktoru se věk ukládá přímo do pole `_age`, nikoli přes vlastnost `Age`. Proto konstruktor sám kontrolu `IsValidAge` neprovede; kontrola je použita při pozdější změně vlastnosti `Age`.

## Co si vyzkoušet

1. Změňte hodnoty předané metodě `Avevage` a ověřte vypočítaný průměr.
2. Předejte metodě `Average` jiné pole, například `{ 2, 4, 6 }`. Jaký průměr očekáváte?
3. Zkuste metodě `Average` předat prázdné pole a sledujte vyvolanou výjimku.
4. Vytvořte další objekty `Student` a ověřte, jak se změní `Student.StudentsCount()`.
5. Zavolejte `Student.IsValidAge` s věkem `-1`, `0`, `100` a `101`. Které hodnoty metoda přijme?
6. Vyzkoušejte změnit vlastnost `Age` na neplatnou hodnotu. Porovnejte výsledek s předáním stejné hodnoty konstruktoru.

## Spuštění projektu

Ve Visual Studiu otevřete řešení `PRG-2026.sln`, nastavte projekt `08-statika` jako spouštěný a použijte `F5` nebo `Ctrl+F5`.

Z příkazové řádky můžete projekt spustit takto:

```bash
dotnet run --project 08-statika/08-statika.csproj
```

## Shrnutí

- Statický člen patří třídě a volá se přes její název.
- Instanční člen patří konkrétnímu objektu.
- Statická třída sdružuje funkce, které nepotřebují stav jednotlivých objektů; nelze z ní vytvořit instanci.
- Statické pole sdílí všechny objekty dané třídy.
- Statická metoda může pracovat s parametry a statickými členy, ale ne přímo s instančními členy.
- Třída může obsahovat současně statické i instanční členy.
