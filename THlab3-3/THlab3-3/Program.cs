using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using THlab3_3;

namespace THlab3_3
{
    class HinhVe
    {
        public virtual double DienTich()
        {
            return 0;
        }
        public virtual void Nhap()
        {
        }

        public virtual void Xuat()
        {
            Console.WriteLine("Dien tich: " + DienTich());
        }
    }
    class HinhChuNhat : HinhVe
    {
        public double Dai { get; set; }
        public double Rong { get; set; }

        public override void Nhap()
        {
            Console.Write("Nhap chieu dai: ");
            Dai = double.Parse(Console.ReadLine());

            Console.Write("Nhap chieu rong: ");
            Rong = double.Parse(Console.ReadLine());
        }

        public override double DienTich()
        {
            return Dai * Rong;
        }
    }
    class HinhVuong : HinhChuNhat
    {
        public override void Nhap()
        {
            Console.Write("Nhap canh: ");
            Dai = Rong = double.Parse(Console.ReadLine());
        }
    }
    class HinhTron : HinhVe
    {
        public double BanKinh { get; set; }

        public override void Nhap()
        {
            Console.Write("Nhap ban kinh: ");
            BanKinh = double.Parse(Console.ReadLine());
        }

        public override double DienTich()
        {
            return Math.PI * BanKinh * BanKinh;
        }
    }

}
internal class Program
    {
        static void Main(string[] args)
        {
        HinhVe h;

        Console.WriteLine("Chon hinh:");
        Console.WriteLine("1. Hinh chu nhat");
        Console.WriteLine("2. Hinh vuong");
        Console.WriteLine("3. Hinh tron");

        Console.Write("Nhap lua chon: ");
        int chon = int.Parse(Console.ReadLine());

        switch (chon)
        {
            case 1:
                h = new HinhChuNhat();
                break;
            case 2:
                h = new HinhVuong();
                break;
            case 3:
                h = new HinhTron();
                break;
            default:
                Console.WriteLine("Lua chon ko hop le !");
                return;
        }

        h.Nhap();

        Console.WriteLine("\nKet qua:");
        h.Xuat();
    }
}
