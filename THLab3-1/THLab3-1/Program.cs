using System;
using System.Collections.Generic;
using System.Linq;

class Xe
{
    public string BienSo { get; set; }
    public int NamSX { get; set; }
    public double Gia { get; set; }
    public Xe() { }
    public Xe(string bienSo, int namSX, double gia)
    {
        BienSo = bienSo;
        NamSX = namSX;
        Gia = gia;
    }

    public virtual void Nhap()
    {
        Console.Write("Nhap bien so: ");
        BienSo = Console.ReadLine();

        Console.Write("Nhap nam san xuat: ");
        NamSX = int.Parse(Console.ReadLine());

        Console.Write("Nhap gia (trieu): ");
        Gia = double.Parse(Console.ReadLine());
    }

    public virtual void Xuat()
    {
        Console.WriteLine($"Bien so: {BienSo}, Nam SX: {NamSX}, Gia: {Gia}");
    }
}

class XeCon : Xe
{
    public int SoCho { get; set; }
    public string LoaiXe { get; set; }

    public XeCon() : base() { }

    public XeCon(string bienSo, int namSX, double gia, int soCho, string loaiXe)
        : base(bienSo, namSX, gia)
    {
        SoCho = soCho;
        LoaiXe = loaiXe;
    }

    public override void Nhap()
    {
        base.Nhap();

        Console.Write("Nhap so cho: ");
        SoCho = int.Parse(Console.ReadLine());

        Console.Write("Nhap loai xe (sedan/SUV/ban tai): ");
        LoaiXe = Console.ReadLine();
    }

    public override void Xuat()
    {
        base.Xuat();
        Console.WriteLine($"So cho: {SoCho}, Loai xe: {LoaiXe}");
    }
}

class Program
{
    static void Main()
    {
        List<XeCon> ds = new List<XeCon>();

        Console.Write("Nhap so luong xe: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nNhap xe thu {i + 1}:");
            XeCon xe = new XeCon();
            xe.Nhap();
            ds.Add(xe);
        }

        Console.WriteLine("\nDanh sach xe:");
        foreach (var xe in ds)
        {
            xe.Xuat();
        }
        double min = ds.Min(x => x.Gia);
        double max = ds.Max(x => x.Gia);

        Console.WriteLine($"\nGia thap nhat: {min}");
        Console.WriteLine($"Gia cao nhat: {max}");
        Console.Write("\nNhap 2 so dau bien so: ");
        string prefix = Console.ReadLine();

        var ketQua = ds.Where(x => x.BienSo.StartsWith(prefix));

        Console.WriteLine("Xe co bien so phu hop:");
        foreach (var xe in ketQua)
        {
            xe.Xuat();
        }
        ds = ds.OrderBy(x => x.NamSX).ToList();

        Console.WriteLine("\nDanh sach sau khi sap xep theo nam SX:");
        foreach (var xe in ds)
        {
            xe.Xuat();
        }
    }
}