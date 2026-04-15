using System;
using System.Collections.Generic;

class Stack
{
    private List<int> stack;
    private int top;
    private int maxSize;

    public Stack(int maxSize = 100)
    {
        this.stack = new List<int>();
        this.top = -1;
        this.maxSize = maxSize;
    }

    public void Push(int data)
    {
        if (stack.Count < maxSize)
        {
            stack.Add(data);
            top++;
        }
        else
        {
            Console.WriteLine("Stack is full!");
        }
    }

    public int Pop()
    {
        if (!IsEmpty())
        {
            int data = stack[top];
            stack.RemoveAt(top);
            top--;
            return data;
        }
        else
        {
            Console.WriteLine("Stack is empty!");
            return -1; // Return -1 if stack is empty
        }
    }

    public int Peek()
    {
        if (!IsEmpty())
        {
            return stack[top];
        }
        else
        {
            Console.WriteLine("Stack is empty!");
            return -1;
        }
    }

    public bool IsEmpty()
    {
        return stack.Count == 0;
    }

    public void Print()
    {
        Console.WriteLine("Stack contents: " + string.Join(", ", stack));
    }
}

class Program
{
    static void PrimeFactorization(int n)
    {
        Stack stack = new Stack();
        int factor = 2;
        while (n > 1)
        {
            while (n % factor == 0)
            {
                stack.Push(factor);
                n /= factor;
            }
            factor++;
        }

        // Lấy kết quả từ stack và in ra theo thứ tự ngược
        List<int> result = new List<int>();
        while (!stack.IsEmpty())
        {
            result.Add(stack.Pop());
        }

        if (result.Count == 0)
            Console.WriteLine("Output: (no factors)");
        else
            Console.WriteLine("Output: " + string.Join(" * ", result));
    }

    static string ConvertToBase(int n, int baseValue)
    {
        Stack stack = new Stack();
        string digits = "0123456789ABCDEF";

        if (n == 0) return "0";

        // Chuyển đổi sang cơ số bất kỳ
        while (n > 0)
        {
            stack.Push(n % baseValue);
            n /= baseValue;
        }

        // Lấy kết quả từ stack để in ra
        string result = "";
        while (!stack.IsEmpty())
        {
            result += digits[stack.Pop()];
        }
        return result;
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Select an option:");
            Console.WriteLine("1) Prime factorization");
            Console.WriteLine("2) Convert to binary and hexadecimal");
            Console.WriteLine("3) Exit");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter a number to factorize: ");
                if (int.TryParse(Console.ReadLine(), out int number) && number > 0)
                {
                    PrimeFactorization(number);
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter a positive integer.");
                }
            }
            else if (choice == "2")
            {
                Console.Write("Enter a number to convert: ");
                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    Console.WriteLine("Binary: " + ConvertToBase(number, 2)); // Hệ nhị phân
                    Console.WriteLine("Hexadecimal: " + ConvertToBase(number, 16)); // Hệ thập lục phân
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter an integer.");
                }
            }
            else if (choice == "3")
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please choose 1, 2 or 3.");
            }
        }
    }
}