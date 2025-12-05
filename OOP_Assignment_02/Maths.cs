using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_02
{
    internal class Maths
    {
        public double n1 {get;set;}
        public double n2 {get;set;}

        public static double sum(double n1 ,double n2)
        {
            return n1 + n2;
        }
        public static double sub(double n1, double n2)
        {
            return n1 - n2;
        }
        public static double multiply(double n1, double n2)
        {
            return n1 * n2;
        }
        public static double devision(double n1, double n2)
        {
            if (n2 == 0)
            {
                Console.WriteLine("Cannot divide by zero!");
                return double.NaN;
            }
            return n1 / n2;
        }
    }
}
