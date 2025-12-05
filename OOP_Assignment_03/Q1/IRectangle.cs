using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_03.Q1
{
    internal interface IRectangle : IShape
    {
        public double Length { get; set; }
        public double Width { get; set; }
    }
}
