using System;
using System.Collections.Generic;
using System.Linq;
abstract class Shape
{
    public string Name { get; set; }

    public Shape(string name)
    {
        Name = name;
    }

    public abstract double Area();

    public virtual void Input() { }

    public virtual void Output()
    {
        Console.WriteLine("Ten hinh: " + Name);
    }
}
class hinhchunhat : Shape
{
    public double chieudai;
    public double chieurong;

    public hinhchunhat() : base("hinhchunhat") { }

    public override void Input()
    {
        Console.Write("Nhap chieu dai: ");
        chieudai = double.Parse(Console.ReadLine());
        Console.Write("Nhap chieu rong: ");
        chieurong = double.Parse(Console.ReadLine());
    }

    public override double Area()
    {
        return chieudai * chieurong;
    }

    public override void Output()
    {
        base.Output();
        Console.WriteLine($"chieudai = {chieudai}, chieurong = {chieurong}");
        Console.WriteLine($"Dien tich = {Area()}");
    }
}
class vuong : hinhchunhat
{
    public vuong()
    {
        Name = "vuong";
    }

    public override void Input()
    {
        Console.Write("Nhap canh: ");
        chieudai = chieurong = double.Parse(Console.ReadLine());
    }
}
class tron : Shape
{
    public double bankinh;

    public tron() : base("vuong") { }

    public override void Input()
    {
        Console.Write("Nhap ban kinh: ");
        bankinh = double.Parse(Console.ReadLine());
    }

    public override double Area()
    {
        return Math.PI * bankinh * bankinh;
    }

    public override void Output()
    {
        base.Output();
        Console.WriteLine($"bankinh = {bankinh}");
        Console.WriteLine($"Dien tich = {Area()}");
    }
}
class tamgiac : Shape
{
    public double a, b, c;

    public tamgiac() : base("tamgiac") { }

    public override void Input()
    {
        Console.Write("Nhap a: ");
        a = double.Parse(Console.ReadLine());
        Console.Write("Nhap b: ");
        b = double.Parse(Console.ReadLine());
        Console.Write("Nhap c: ");
        c = double.Parse(Console.ReadLine());
    }

    public override double Area()
    {
        double p = (a + b + c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    public override void Output()
    {
        base.Output();
        Console.WriteLine($"a = {a}, b = {b}, c = {c}");
        Console.WriteLine($"Dien tich = {Area()}");
    }

    class Program
    {
        static void Main()
        {
            List<Shape> list = new List<Shape>();

            Console.Write("Nhap so luong hinh: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("\nChon loai hinh:");
                Console.WriteLine("1. Hinh chu nhat");
                Console.WriteLine("2. Vuong");
                Console.WriteLine("3. Tron");
                Console.WriteLine("4. Tam giac");
                Console.Write("Lua chon: ");

                int choice = int.Parse(Console.ReadLine());
                Shape s = null;

                switch (choice)
                {
                    case 1: s = new hinhchunhat(); break;
                    case 2: s = new vuong(); break;
                    case 3: s = new tron(); break;
                    case 4: s = new tamgiac(); break;
                    default:
                        Console.WriteLine("Sai lua chon !");
                        i--;
                        continue;
                }

                s.Input();
                list.Add(s);
            }
            Console.WriteLine("\n--- DANH SÁCH HÌNH ---");
            foreach (var s in list)
            {
                s.Output();
                Console.WriteLine("------------------");
            }
            Shape max = list[0];
            foreach (var s in list)
            {
                if (s.Area() > max.Area())
                    max = s;
            }

            Console.WriteLine("\nHinh co dien tich lon nhat:");
            max.Output();
            list.Sort((a, b) => b.Area().CompareTo(a.Area()));

            Console.WriteLine("\nDanh sach sau khi xep giam dan:");
            foreach (var s in list)
            {
                Console.WriteLine($"{s.Name} - Dien tich: {s.Area()}");
            }
            ;
        }
    }
    }