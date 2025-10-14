using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Random random = new Random();
        int num1 = random.Next(1,21);
        int num2 = random.Next(1,21);
        int num3 = random.Next(1,21);
        double dec_num = random.NextDouble();
        
        
        Console.WriteLine (num1);
        Console.WriteLine (num2);
        Console.WriteLine (num3);
        Console.WriteLine (dec_num);
        
        Console.ReadLine ();
  
        
    }
}