using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_03.Q1
{
    
        internal class Circle : ICircle
        {
            public double Radius { get; set; }

            public double Area => Math.PI * Radius * Radius;

            public Circle(double radius)
            {
                this.Radius = radius;
            }

            public void DisplayShapeInfo()
            {
                Console.WriteLine($"Circle Radius: {Radius} | Area: {Area:0.00}");
            }
        }

    
}
