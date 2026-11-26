using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07_trida
{
    public class Kruh
    {
        // Atribut
        private double _polomer;
        // Vlastnost
        public double Polomer
        {
            get { return _polomer; }
            set
            {
                if (value >= 0) { _polomer = value; }
                else
                {
                    throw new ArgumentOutOfRangeException("Polomer nesmí byt nula");
                }
            }
        }
        public string? Barva { get; set; }

        // Vypočítavaná vlastnost
        public double Obsah
        {
            get { return _polomer * _polomer * Math.PI; }
        }
        // Konstruktor
        public Kruh(double polomer = 1, string? barva = null)
        {
            this.Polomer = polomer;
            this.Barva = barva;
        }

        // metedody
        public void zmenVelikost(double kouficient)
        {

            this._polomer = this._polomer * kouficient;

        }

        private string vypisPolomerAObsah()
        {
            return $"Polomer: {this.Polomer}, obsah: {this.Obsah}";
        }

        public string vypisInfo()
        {
            if (this.Barva == null)
            {
                return vypisPolomerAObsah();
            }
            else
            {

                string info = vypisPolomerAObsah();
                return info + $", barva:{this.Barva}";

            }
        }
    }
}
