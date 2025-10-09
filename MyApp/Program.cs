using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Oddiy Calculator ===");

        while (true)
        {
            Console.Write("Birinchi sonni kiriting: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Amalni kiriting (+, -, *, /) yoki 'exit' chiqish uchun: ");
            string op = Console.ReadLine();

            if (op.ToLower() == "exit")
                break;

            Console.Write("Ikkinchi sonni kiriting: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                    {
                        Console.WriteLine("0 ga bo‘lish mumkin emas!");
                        continue;
                    }
                    break;
                default:
                    Console.WriteLine("Noto‘g‘ri amal!");
                    continue;
            }

            Console.WriteLine($"Natija: {result}\n");
        }

        Console.WriteLine("Dastur tugadi. Xayr!");
    }
}