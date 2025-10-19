using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shapes[] arr = new Shapes[3];
            arr[0] = new Rectangle(30, 17, "red");
            arr[1] = new Circle(40, "pink");
            arr[2] = new Square(20, "blue");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine("Area:" + arr[i].Area());
                Console.WriteLine("Perimeter:" + arr[i].Perimeter());
            }
        }
    }
}
