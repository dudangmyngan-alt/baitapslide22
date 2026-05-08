using System.Runtime.CompilerServices;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\n===== BÀI TẬP =====");
            Console.WriteLine("1. Kiểm tra tam giác");
            Console.WriteLine("2. Tính tổng & trung bình 10 số");
            Console.WriteLine("3. Bảng cửu chương");
            Console.WriteLine("4. In tam giác số ");
            Console.WriteLine("6. Harmonic series");
            Console.WriteLine("7. Tìm số hoàn hảo");
            Console.WriteLine("8. Kiểm tra số nguyên tố");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: Bai1(); break;
                case 2: Bai2(); break;
                case 3: Bai3(); break;
                case 4: Bai4(); break;
                case 6: Bai6(); break;
                case 7: Bai7(); break;
                case 8: Bai8(); break;
                case 0: return;
            }
        }
    }
    //=====Bài 1=====
    static void Bai1()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Nhập cạnh a: ");
        double a;
        a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Nhập cạnh b: ");
        double b;
        b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Nhập cạnh c: ");
        double c;
        c = Convert.ToDouble(Console.ReadLine());
        if (a + b > c && a + c > b && b + c > a)
        {
            Console.WriteLine("Là tam giác");
            if (a == b && b == c)
            {
                Console.WriteLine("Tam giác đều");
            }
            else if (a == b || b == c || a == c)
            {
                Console.WriteLine("Tam giác cân");
            }
            else
            {
                Console.WriteLine("Tam giác thường");
            }
        }
        else
        {
            Console.WriteLine("Không phải là tam giác");
        }

    }
    //=====Bài 2=====
    static void Bai2()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        double sum = 0;
        double number;
        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Nhập số thứ " + i + ": ");
            number = Convert.ToDouble(Console.ReadLine());
            sum = sum + number;
        }
        Console.WriteLine("Tổng các số trên bằng: " + sum);
        double average = 0;
        average = sum / 10;
        Console.WriteLine("Trunhg bình cộng các số trên bằng:" + average);
    }
    //=====Bài 3=====
    static void Bai3()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        double number = 0;
        Console.Write("Nhập 1 số:");
        number = Convert.ToDouble(Console.ReadLine());
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(number + "x " + i + "= " + number * i);
        }
    }
    //=====Bài 4=====
    static void Bai4()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= i; j++)
                Console.Write(j);
            Console.WriteLine();
        }
    }
    //=====Bài 6=====
    static void Bai6()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine());

        double sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum += 1.0 / i;
            Console.Write("1/" + i + " ");
        }

        Console.WriteLine("\nTổng = " + sum);
    }
    //=====Bài 7=====
    static void Bai7()
    {
        Console.Write("Nhập giới hạn: ");
        int limit = int.Parse(Console.ReadLine());

        for (int i = 1; i <= limit; i++)
        {
            int sum = 0;

            for (int j = 1; j < i; j++)
                if (i % j == 0)
                    sum += j;

            if (sum == i)
                Console.WriteLine(i + " là số hoàn hảo");
        }
    }
    //=====Bài 8=====
    static void Bai8()
    {
        Console.Write("Nhập số: ");
        int n = int.Parse(Console.ReadLine());

        bool isPrime = true;

        if (n < 2) isPrime = false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
            {
                isPrime = false;
                break;
            }
        }

        Console.WriteLine(isPrime ? "Là số nguyên tố" : "Không phải số nguyên tố");
    }
}
