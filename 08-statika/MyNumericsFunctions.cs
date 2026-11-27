using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_statika
{
    public static class MyNumericsFunctions
    {

        public static double Avevage(double x, double y)
        {

            return (x + y) / 2;

        }

        public static double Average(double[] values)
        {

            if (values == null || values.Length == 0) throw new ArgumentException("Pole musí obsahovat hodnoty");

            double sum = 0;

            foreach (double value in values)
            {
                sum += value;
            }

            return sum / values.Length;

        }

    }
}
