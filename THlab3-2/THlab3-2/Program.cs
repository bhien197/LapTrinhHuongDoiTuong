using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanVien
{
    class NhanVien
    {
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }

        public virtual double TinhLuong()
        {
            return 0;
        }

        public virtual void Nhap()
        {
            Console.Write("Nhap ho va ten: ");
            HoTen = Console.ReadLine();

            Console.Write("Nhap ngay sinh (MM/dd/yyyy): ");
            NgaySinh = DateTime.Parse(Console.ReadLine());
        }

        public virtual void Xuat()
        {
            Console.WriteLine($"Ho ten: {HoTen}, Ngay sinh: {NgaySinh.ToShortDateString()}, Luong: {TinhLuong()}");
        }
    }
    class NhanVienVanPhong : NhanVien
    {
        public int SoNgayLamViec { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap so ngay lam viec: ");
            SoNgayLamViec = int.Parse(Console.ReadLine());
        }

        public override double TinhLuong()
        {
            return SoNgayLamViec * 100000;
        }

        public override void Xuat()
        {
            base.Xuat();
        }
    }
    class NhanVienSanXuat : NhanVien
    {
        public double LuongCanBan { get; set; }
        public int SoSanPham { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap luong can ban: ");
            LuongCanBan = double.Parse(Console.ReadLine());

            Console.Write("Nhap so san pham: ");
            SoSanPham = int.Parse(Console.ReadLine());
        }

        public override double TinhLuong()
        {
            return LuongCanBan + SoSanPham * 5000;
        }

        public override void Xuat()
        {
            base.Xuat();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<NhanVien> ds = new List<NhanVien>();

            Console.Write("Nhap so luong nhan vien: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhan vien thu {i + 1}");
                Console.Write("Chon loai (1: Van phong, 2: San xuat): ");
                int loai = int.Parse(Console.ReadLine());

                NhanVien nv;

                if (loai == 1)
                    nv = new NhanVienVanPhong();
                else
                    nv = new NhanVienSanXuat();

                nv.Nhap();
                ds.Add(nv);
            }

            Console.WriteLine("\n=== DANH SACH NHAN VIEN ===");
            foreach (var nv in ds)
            {
                nv.Xuat();
            }
            var sapXep = ds.OrderByDescending(nv => nv.TinhLuong());

            Console.WriteLine("\n=== DANH SACH SAU KHI SAP XEP ===");
            foreach (var nv in sapXep)
            {
                nv.Xuat();
            }
        }
    }
}
