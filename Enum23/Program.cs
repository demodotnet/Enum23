using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enum23
{
    /*Enum:(Enumerator):
     * Enum is a value type.
     * To define enum we have to use a keyword called "enum".
     * using enum  we can create our own user defined type.
     * enum is a collection of string constants which represents integer constants.
     * 
     * 
     * 
     */
    enum weekdays
    {
        Monday=1,
        Tuesday=2,
        Wednesday=3,
        Thursday=4,
        Friday=5,
        Saturday=6,
        Sunday=7,

    }
    class myclass
    {
        internal static void Display(weekdays d)
        {
            switch (d)
            {
                case weekdays.Monday:
                    Console.WriteLine("Today is first day of the week");
                    break;
                case weekdays.Tuesday:
                    Console.WriteLine("Today is 2nd day ");
                    break;
                case weekdays.Wednesday:
                    Console.WriteLine("Today 3rd day");
                    break;
                case weekdays.Thursday:
                    Console.WriteLine("Today 4th day");
                    break;
                case weekdays.Friday:
                    Console.WriteLine("Today 5th day");
                    break;
                case weekdays.Saturday:
                    Console.WriteLine("Today 6th day");
                    break;
                case weekdays.Sunday:
                    Console.WriteLine("Today last day of the week");
                    break;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
                weekdays day=weekdays.Saturday;
                myclass.Display(day);

        }
    }
}
