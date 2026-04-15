using System;

namespace ViTrung
{
    class Program
    {
        static void Main(string[] args)
        {
            long n;
            int h;
            long ketQua;
            Console.Write("Nhap so vi trung ban dau: ");
            n = long.Parse(Console.ReadLine());
            Console.Write("Nhap so gio: ");
            h = int.Parse(Console.ReadLine());
            ketQua = n * (long)Math.Pow(2, h);
            Console.WriteLine("So vi trung sau {0} gio la: {1}", h, ketQua);
        }
    }
}