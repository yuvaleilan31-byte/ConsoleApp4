using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ConsoleApp4 
{
    internal class Rectangle: Shapes
    {
        public double length;
        public double width;        
        public double Length{
            get { return length; }
            set
            {
                if(value > 0)
                    this.length = value;
                else
                    throw new ArgumentOutOfRangeException("must be a positive number(you entered: " + value + ").");
            }
        }

        public double Width
        {
            get { return Width; }
            set
            {
                if (value > 0)
                    this.Width = value;
                else
                    throw new ArgumentOutOfRangeException("must be a positive number(you entered: " + value + ").");
           }
        }

        public Rectangle(double length, double width, String color) : base(color)
        {
            this.length = length;
            this.width = width;

        }


        public override double Area()
        {
            return this.length * this.width;
        }
        public override double Perimeter()
        {
            return this.width * 2 + this.length * 2;
        }
    }
}
