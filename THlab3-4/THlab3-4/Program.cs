using System;
using System.Collections.Generic;
using System.Linq;

class Printer
{
    protected string hangSX;
    protected double giaBan;

    public Printer() { }

    public Printer(string hangSX, double giaBan)
    {
        this.hangSX = hangSX;
        this.giaBan = giaBan;
    }

    public virtual void Nhap()
    {
        Console.Write("Nhập hãng sản xuất: ");
        hangSX = Console.ReadLine();

        Console.Write("Nhập giá bán: ");
        giaBan = double.Parse(Console.ReadLine());
    }

    public virtual void Xuat()
    {
        Console.Write($"Hãng: {hangSX}, Giá: {giaBan}");
    }

    public double GetGia()
    {
        return giaBan;
    }

    public string GetHang()
    {
        return hangSX;
    }
}

class LaserPrinter : Printer
{
    private string doPhanGiai;

    public LaserPrinter() : base() { }

    public LaserPrinter(string hangSX, double giaBan, string doPhanGiai)
        : base(hangSX, giaBan)
    {
        this.doPhanGiai = doPhanGiai;
    }

    public override void Nhap()
    {
        base.Nhap();
        Console.Write("Nhập độ phân giải (vd: 1200x1200): ");
        doPhanGiai = Console.ReadLine();
    }

    public override void Xuat()
    {
        base.Xuat();
        Console.WriteLine($", Độ phân giải: {doPhanGiai}");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<LaserPrinter> ds = new List<LaserPrinter>();

        Console.Write("Nhập số lượng máy in: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nNhập máy in thứ {i + 1}:");
            LaserPrinter p = new LaserPrinter();
            p.Nhap();
            ds.Add(p);
        }


        Console.WriteLine("\n--- DANH SÁCH MÁY IN ---");
        foreach (var p in ds)
        {
            p.Xuat();
        }
        var min = ds.OrderBy(p => p.GetGia()).First();
        var max = ds.OrderByDescending(p => p.GetGia()).First();

        Console.WriteLine("\n--- MÁY GIÁ THẤP NHẤT ---");
        min.Xuat();

        Console.WriteLine("\n--- MÁY GIÁ CAO NHẤT ---");
        max.Xuat();
        Console.Write("\nNhập hãng cần tìm: ");
        string hang = Console.ReadLine();

        var loc = ds.Where(p => p.GetHang().ToLower().Contains(hang.ToLower()));

        Console.WriteLine("\n--- KẾT QUẢ LỌC ---");
        foreach (var p in loc)
        {
            p.Xuat();
        }
        var sapXep = ds.OrderBy(p => p.GetGia()).ToList();

        Console.WriteLine("\n--- DANH SÁCH SAU SẮP XẾP ---");
        foreach (var p in sapXep)
        {
            p.Xuat();
        }
    }
}