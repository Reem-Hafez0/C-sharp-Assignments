using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_03.Q1
{
    internal class Rectangle : IRectangle
    {
        public double Width { get; set; }
        public double Length { get; set; }

        public double Area => Length * Width;

        public Rectangle(double length, double width)
        {
            this.Length = length;
            this.Width = width;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine(
                $"Rectangle -> Length: {Length}, Width: {Width}, Area: {Area:0.00}"
            );
        }
    }

}
