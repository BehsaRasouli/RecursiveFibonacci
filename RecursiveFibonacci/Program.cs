using System;

class Program
{
    // متد بازگشتی فیبوناچی 
    static int Fib(int n)
    {
        if (n <= 1)
            return n;                 // 0 و 1 همون خودشونه
        else
            return Fib(n - 1) + Fib(n - 2);  // جمع دو تا قبلی
    }

    static void Main(string[] args)
    {
        Console.WriteLine("برنامه سری فیبوناچی با روش بازگشتی");
        Console.WriteLine("=======================================");

        Console.Write("تا چندمین جمله فیبوناچی رو می‌خوای ببینم؟ (مثلاً 10) → ");
        int meghdar = Convert.ToInt32(Console.ReadLine());

        // چک کردم منفی نباشه
        if (meghdar < 0)
        {
            Console.WriteLine("داداش منفی مگه میشه؟! از صفر شروع می‌کنم");
            meghdar = 0;
        }

        Console.WriteLine("\nسری فیبوناچی تا جمله‌ی " + meghdar + " اینه:\n");

        // اگه صفر خواست فقط صفر نشون بده
        if (meghdar == 0)
        {
            Console.WriteLine("0");
        }
        else
        {
            for (int i = 0; i < meghdar; i++)
            {
                Console.Write(Fib(i) + "  ");

                // هر 10 تا یه خط جدید که قشنگ بشه (خودم اضافه کردم)
                if ((i + 1) % 10 == 0)
                    Console.WriteLine();
            }
        }

        Console.WriteLine("\n\nتموم شد رفیق! یه کلید بزن بسته بشه...");
        Console.ReadKey();
    }
}