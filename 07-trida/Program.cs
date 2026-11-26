using _07_trida;

// Napište funkci která každé sudé číslo v poli vynásobí 2, lichá nechá a to celé vrátí jako nové pole 
int[] ModifikujPole(int[] pole, int a = 2)
{

    int[] novePole = new int[pole.Length];
    for (int i = 0; i < pole.Length; i++)
    {
        if (pole[i] % 2 == 0)
        {

            novePole[i] = pole[i] * a;
        }
        else
        {
            novePole[i] = pole[i];
        }
    }
    return novePole;
}



Kruh kruh = new Kruh();
Console.WriteLine(kruh.vypisInfo());

kruh.Barva = "Modrá";

kruh.Polomer = 10;

Console.WriteLine(kruh.vypisInfo());

