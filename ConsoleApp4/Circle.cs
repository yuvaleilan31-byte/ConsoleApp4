using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Circle : Shapes
    {
        private double radius;
        public double Radius
        {
            get { return this.radius; }
            set {
                if (0 < value) 
                    this.radius = value;
                else
                    throw new ArgumentOutOfRangeException("must be a positive number(you entered: " + value + ").");

                }
        }


        public Circle(double radius, String color) : base(color)
        {
            this.radius = radius;
        }
        public override double Area()
        {
            return this.radius * this.radius * Math.PI;
        }
        public override double Perimeter()
        {
            return this.radius * Math.PI * 2;
        }
    }
}
