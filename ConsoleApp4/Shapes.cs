using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Shapes
    {
        public String Color { get; set; }

        public Shapes(String color)
        {
            this.Color = color;
        }
        public virtual double Area() { return 0; }
        public virtual double Perimeter() { return 0; }

    }
}
