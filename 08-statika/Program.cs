using _08_statika;

// Statické metody voláme přes název třídy, bez vytvoření objektu.
Console.WriteLine(Math.Abs(-100)); // absolutní hodnota
double odmocnina = Math.Sqrt(100); // druhá odmocnina
Console.WriteLine(odmocnina);


// Metody statické třídy se také volají přes její název.
double prumer = MyNumericsFunctions.Avevage(10, 20);
Console.WriteLine(prumer);

// new MyNumericsFunctions(); chyba, statická třída 


Student.IsValidAge(18); // statická metoda, nezávisí na konkrétním studentovi

double[] pole = { 1, 5, 25.5, 100, 84 };
double prumeZPole = MyNumericsFunctions.Average(pole);

//-----------------

Student karel = new Student("Karel", 16);
Student adam = new Student("Adam", 17);

karel.PrintInfo();
adam.PrintInfo();

// adam.StudentsCount(), chyba nelze volat, statika 
Console.WriteLine(Student.StudentsCount());
