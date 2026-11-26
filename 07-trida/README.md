# 07 - Třídy a objekty v C#

Tento projekt obsahuje ukázku tvorby třídy, atributů, vlastností, konstruktoru a metod v jazyce C#. Všechny příklady najdete v souboru [`Program.cs`](Program.cs) a ukázku třídy v souboru [`Kruh.cs`](Kruh.cs).

[Zpět na přehled repozitáře](../README.md)

## 1. Co je třída

**Třída** je šablona pro vytváření objektů. Představuje datový typ, který může obsahovat vlastnosti a chování.

```csharp
public class Kruh
{
    // datové členy třídy
    // vlastnosti a metody
}
```

Třída `Kruh` je deklarována v namespace `_07_trida`. Objekty této třídy vytváříme voláním konstruktoru:

```csharp
Kruh kruh = new Kruh();
```

Klíčové slovo `new` vytvoří nový objekt a proměnná `kruh` na něj odkazuje.

## 2. Atributy a vlastnosti

**Atribut** je proměnná patřící objektu. V třídě `Kruh` uloží poloměr do privátního pole `_polomer`:

```csharp
private double _polomer;
```

Klíčové slovo `private` znamená, že atribut je přístupný jen uvnitř třídy.

**Vlastnost** umožní řízené čtení a zápis hodnoty. Používá `get` pro čtení a `set` pro zápis:

```csharp
public double Polomer
{
    get { return _polomer; }
    set
    {
        if (value >= 0)
        {
            _polomer = value;
        }
        else
        {
            throw new ArgumentOutOfRangeException(
                "Polomer nesmí byt nula");
        }
    }
}
```

Klíčové slovo `value` obsahuje hodnotu, kterou se pokoušíme vlastnosti přiřadit.

```csharp
kruh.Polomer = 10;  // volá set a uloží 10 do _polomer
double r = kruh.Polomer; // volá get
```

Nelze nastavit záporný poloměr:

```csharp
kruh.Polomer = -5; // vyvolá ArgumentOutOfRangeException
```

Aktuální kód u neplatné hodnoty vyhodí výjimku s textem `"Polomer nesmí byt nula"`.

Barva je jednoduchá vlastnost bez vlastní logiky:

```csharp
public string? Barva { get; set; }
```

Otazník u `string?` znamená, že vlastnost může obsahovat i hodnotu `null`.

## 3. Vypočítaná vlastnost

Obsah kruhu se neukládá jako samostatný atribut. Počítá se vždy z aktuálního poloměru:

```csharp
public double Obsah
{
    get { return _polomer * _polomer * Math.PI; }
}
```

Vlastnost `Obsah` má jen `get`, proto ji můžeme číst, ale nemůžeme ji nastavovat:

```csharp
Console.WriteLine(kruh.Obsah);
// kruh.Obsah = 10; // nefunguje, vlastnost nemá set
```

## 4. Konstruktor

**Konstruktor** je speciální metoda, která se provede při vytvoření objektu. Má stejný název jako třída a nevrací hodnotu.

```csharp
public Kruh(double polomer = 1, string? barva = null)
{
    this.Polomer = polomer;
    this.Barva = barva;
}
```

Parametry mají výchozí hodnoty, proto můžeme třídu vytvořit několika způsoby:

```csharp
Kruh a = new Kruh();          // polomer 1, barva null
Kruh b = new Kruh(5);         // polomer 5, barva null
Kruh c = new Kruh(5, "Modrá"); // poloměr 5, barva "Modrá"
```

Klíčové slovo `this` odkazuje na aktuální objekt třídy. Umožňuje jednoznačně rozlišit atribut nebo vlastnost od stejně pojmenovaného parametru.

## 5. Metody třídy

**Metoda** je podprogram patřící třídě. Mění stav objektu nebo vypočítává a vrací hodnotu:

```csharp
public void zmenVelikost(double kouficient)
{
    this._polomer = this._polomer * kouficient;
}

public string vypisInfo()
{
    // vytvoří textový popis kruhu
}
```

Metodu voláme na konkrétní objekt:

```csharp
kruh.zmenVelikost(2);
Console.WriteLine(kruh.vypisInfo());
```

Metoda `vypisPolomerAObsah` je privátní, proto ji můžeme volat jen uvnitř třídy. Veřejná metoda `vypisInfo` ji používá jako pomocnou metodu.

```csharp
private string vypisPolomerAObsah()
{
    return $"Polomer: {this.Polomer}, obsah: {this.Obsah}";
}
```

## 6. Úrovně přístupu

| Modifikátor | Přístup |
|---|---|
| `public` | dostupné i mimo třídu |
| `private` | dostupné jen uvnitř třídy |

Při návrhu třídy skrýváme implementační detaily jako `_polomer` a nabízíme řízené rozhraní jako vlastnost `Polomer` a metody.

## 7. Práce s objektem v `Program.cs`

V souboru `Program.cs` nejprve vytvoříme kruh s výchozí poloměr a bez barvy:

```csharp
Kruh kruh = new Kruh();
Console.WriteLine(kruh.vypisInfo());
```

Výstup bude podobný:

```text
Polomer: 1, obsah: 3.141592653589793
```

Potom nastavíme barvu a poloměr:

```csharp
kruh.Barva = "Modrá";
kruh.Polomer = 10;

Console.WriteLine(kruh.vypisInfo());
```

Výstup doplní barvu a vypočítá nový obsah.

## 8. Modifikace pole

Program obsahuje také lokální funkci `ModifikujPole`. Dostane původní pole a vynásobí každé sudé číslo parametrem `a`. Lichá čísla nechává nezměněna.

```csharp
int[] ModifikujPole(int[] pole, int a = 2)
{
    int[] novePole = new int[pole.Length];

    for (int i = 0; i < pole.Length; i++)
    {
        novePole[i] = pole[i] % 2 == 0
            ? pole[i] * a
            : pole[i];
    }

    return novePole;
}
```

Funkce vrací nové pole, proto původní pole nezmění. Parametr `a` je volitelný, pokud ho při volání neuvedeme, použije se hodnota `2`.

```csharp
int[] původní = { 1, 2, 3, 4 };
int[] výsledek = ModifikujPole(původní); // 1, 4, 3, 8
// původní zůstává 1, 2, 3, 4
```

## Co si vyzkoušet

1. Vytvořte kruh s poloměrem `5` a barvou `"Červená"`.
2. Změňte poloměr na `3` a vypište nový obsah.
3. Vyzkoušejte, co se stane, když nastavíte záporný poloměr.
4. Zavolejte `zmenVelikost(2)` a vypište výslednou informaci.
5. V metodě `ModifikujPole` zkuste předat jinou hodnotu parametru `a`, například `10`.
6. Změňte původní pole a ověřte, zda se výsledné pole změnilo.

## Spusteni projektu

Ve Visual Studiu otevřete řešení `PRG-2026.sln`, nastavte projekt `07-trida` jako spouštěný a použijte `F5` nebo `Ctrl+F5`.

Z příkazové řádky můžete projekt spustit takto:

```bash
dotnet run --project 07-trida/07-trida.csproj
```

## Shrnutí

- Třída je šablona pro vytváření objektů.
- Objekt obsahuje data a metody třídy.
- Atribut je obvykle privátní datový člen objektu.
- Vlastnost řídí přístup k atributu pomocí `get` a `set`.
- Vypočítaná vlastnost vrací hodnotu vypočtenou z jiných členů třídy.
- Konstruktor inicializuje novy objekt.
- `public` zpřístupňuje člen třídy, `private` ho skrývá uvnitř třídy.
- `string?` umi reprezentovat text i hodnotu `null`.
