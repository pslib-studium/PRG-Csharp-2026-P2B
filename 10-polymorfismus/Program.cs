using System;
using _11_polymorfismus;

Console.WriteLine("Ukázka použití tříd Zamestnanec a Manager:");

var zam1 = new Zamestnanec("Jan", "Novák", "0000000011", 30, "Vývojář", 300);
var zam2 = new Zamestnanec("Petr", "Svoboda", "2000000002", 25, "Tester", 200);
var man = new Manager("Eva", "Novotná", "3300000000", 40, bonus: 5000, zakladniPlat: 350);

Zamestnanec[] zamestnanci = { zam1, zam2, man };

foreach (Zamestnanec zamestnanec in zamestnanci)
{
    Console.WriteLine($"{zamestnanec.Jmeno} {zamestnanec.Prijmeni} – plat za 40 hodin: {zamestnanec.VypoctiPlat(40)} Kč");
}
