using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inf04_czworkowa
{
    /*
    klasa: NumberChecker
    opis: klasa sprawdzająca czy liczba zawiera cyfrę 4
    pola:
        isFourNumber - tablica booli, gdzie indeks reprezentuje liczbę, a wartość true oznacza, że liczba zawiera cyfrę 4
     */
    class NumberChecker
    {
        private bool[] isFourNumber = new bool[10001];

        public NumberChecker()
        {

        }
    }

    /*
    klasa: Program
    opis: klasa główna programu
    pola: brak
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            var checker = new NumberChecker();
        }
    }
}
