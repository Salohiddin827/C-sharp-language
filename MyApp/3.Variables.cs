using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int x; //declaration
        x=123; // initialization
        int y = 321; //declaration +initialization
        int z = x + y;
        Console.WriteLine(x);
        
        Console.WriteLine(y);
        
        Console.WriteLine($" {x}  {y} ");
        
        int age = 19;
        double height = 173.1;
        bool alive = true;
        char symbol = '@';
        string name = "Salohiddin";
        Console.WriteLine("Your age is " + age);
        Console.WriteLine("Your height is " + height + " cm");
        Console.WriteLine("Are you alive? " + alive);
        Console.WriteLine("Your symbol is " + symbol);
        Console.WriteLine("Your name is " + name);
        String userName = symbol + name;
        Console.WriteLine("Your username is " + userName);
        Console.ReadKey();
        
    }
}