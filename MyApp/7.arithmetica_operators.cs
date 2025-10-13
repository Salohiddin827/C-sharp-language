using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int friends = 10;
        //friends = friends +1
        //friends +=2;
        //friends ++;
        
        //friends = friends -1;
        //friends -=2;
        //friends --;
        
        //friends = friends *2;
        //friends *=2;
        
        
        //friends = friends /2;
        //friends /=2;
        
        int remainder = friends % 2;
       
        Console.WriteLine (remainder);
        Console.ReadKey();
        
    }
}