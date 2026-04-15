using Bai2_4;
using System;

namespace Bai2_4
{
    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }
        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }
        public void Move(double dx, double dy)
        {
            X += dx;
            Y += dy;
        }
        public override string ToString()
        {
            return $"({X},{Y})";
        }
    }
    //Khai báo lớp hình tròn
    public class Circle
    {
        public double Radius { get; set; }
        public double Center { get; set; }
        public Circle(double radius, Point center)
        {
            Radius = radius;
            Center = center;
        }
        public double Area()
        {
            return Math.PI * Radius * Radius;
        }
        public void Move(double dx, double dy)
        {
            Center.Move(dx, dy);
        }
        public override string ToString()
        {
            return $"Circle: Center={Center}, Radius={Radius}, Area={Area():F2}";
        }
    }
} // End of Circle class


// Main program 
class Program
{
    static void Main()
    {
        List<Cricle> cricle = new List<Circle>
            {
                new Circle(3, new Point(0, 0)),
                new Circle(5, new Point(1, 1)),
                new Circle(2, new Point(-3, 4)),
            };
            Console.WriteLine("Danh sach cac hinh tron:");
        foreach (var circle in Circle)
        {
            Console.WriteLine(circle);
        }
        Console.WriteLine("\nDi chuyen cac hinh tron(dx = 2, dy = 3:)");
        foreach (var circle in Circle)
        {
            circle.Move(2, 3);
            Console.WriteLine(circle);
        }
    }// End of class Program
}
