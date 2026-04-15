using System;
class Program
{
    static void Main(string[] args)
    {
        PhanSo p1 = new PhanSo(0, 1);
        PhanSo p2 = new PhanSo(0, 1);

        Console.WriteLine("Nhap phan so 1");
        p1.Nhap();

        Console.WriteLine("Nhap phan so 2");
        p2.Nhap();

        Console.Write("Phan so 1: ");
        p1.Xuat();

        Console.Write("Phan so 2: ");
        p2.Xuat();

        PhanSo tong = p1.Cong(p2);
        Console.Write("Tong: ");
        tong.Xuat();

        PhanSo hieu = p1.Tru(p2);
        Console.Write("Hieu: ");
        hieu.Xuat();
    }
}
class PhanSo
{
    private int _tuSo;
    private int _mauSo;

    // Constructor
    public PhanSo(int ts, int ms)
    {
        _tuSo = ts;
        _mauSo = ms;
    }

    // Constructor sao chép
    public PhanSo(PhanSo p)
    {
        _tuSo = p._tuSo;
        _mauSo = p._mauSo;
    }

    // Nhập phân số
    public void Nhap()
    {
        Console.Write("Nhap tu so: ");
        _tuSo = int.Parse(Console.ReadLine());

        Console.Write("Nhap mau so: ");
        _mauSo = int.Parse(Console.ReadLine());
    }

    // Xuất phân số
    public void Xuat()
    {
        Console.WriteLine(_tuSo + "/" + _mauSo);
    }

    // Tìm UCLN
    private int UCLN(int a, int b)
    {
        while (b != 0)
        {
            int r = a % b;
            a = b;
            b = r;
        }
        return a;
    }

    // Tối giản
    public void ToiGian()
    {
        int u = UCLN(_tuSo, _mauSo);
        _tuSo /= u;
        _mauSo /= u;
    }

    // Cộng
    public PhanSo Cong(PhanSo p)
    {
        int ts = _tuSo * p._mauSo + p._tuSo * _mauSo;
        int ms = _mauSo * p._mauSo;

        return new PhanSo(ts, ms);
    }

    // Trừ
    public PhanSo Tru(PhanSo p)
    {
        int ts = _tuSo * p._mauSo - p._tuSo * _mauSo;
        int ms = _mauSo * p._mauSo;

        return new PhanSo(ts, ms);
    }
}