using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            char phepToan;
            double ketQua = 0;

            // Input: Không thay đổi phần này
            Console.Write("Nhap a = ");
            a = int.Parse(Console.ReadLine());
            Console.Write("Nhap b = ");
            b = int.Parse(Console.ReadLine());
            Console.Write("Nhap phep toan (+,-,*,/): ");
            phepToan = char.Parse(Console.ReadLine());
            if (phepToan == '+')
            {
                ketQua = a + b;
                Console.WriteLine("Ket qua: " + ketQua);
            }
            else if (phepToan == '-')
            {
                ketQua = a - b;
                Console.WriteLine("Ket qua: " + ketQua);
            }
            else if (phepToan == '*')
            {
                ketQua = a * b;
                Console.WriteLine("Ket qua: " + ketQua);
            }
            else if (phepToan == '/')
            {
                if (b == 0)
                {
                    Console.WriteLine("Error!");
                }
                else
                {
                    ketQua = (double)a / b;
                    Console.WriteLine("Ket qua: " + ketQua);
                }
            }
            else
            {
                Console.WriteLine("Phep toan khong hop le!");
            }
        }
    }
}
