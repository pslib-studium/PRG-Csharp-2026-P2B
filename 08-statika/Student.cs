using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_statika
{
    public class Student
    {
        private int _age;

        private static int _studentCount = 0; // statický člen sdílí ho všechny objekty dané třídy



        public int Age
        {

            get { return this._age; }

            set
            {
                if (IsValidAge(value))
                {
                    this._age = value;
                }
                else
                {
                    throw new ArgumentException("neplatný věk");

                }

            }
        }

        public string Name { get; set; }

        public string Class { get; set; }

        public Student(string name, int age)
        {
            this._age = age;
            Name = name;
            _studentCount++;
        }

        public static int StudentsCount() { return _studentCount; }

        public string Info()
        {
            return $"{Name}, {Age} let";
        }

        public void PrintInfo()
        {

            Console.WriteLine(Info());
        }
        public static bool IsValidAge(int age)
        {
            return age >= 0 && age <= 100;
        }
    }
}
