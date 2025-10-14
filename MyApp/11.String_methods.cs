using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
       String fullName = "Salohiddin";
       fullName = fullName.ToUpper();
       
       String phoneNumber = "123-456-789";
       phoneNumber = phoneNumber.Replace("-","/");
       
       String userName = fullName.Insert(0,"Mr.");
       
       String firstName = fullName.Substring(0,4);
       String lastName = fullName.Substring(4,6);
        
        
        Console.WriteLine(fullName);
        Console.WriteLine(phoneNumber);
        Console.WriteLine(userName);
        Console.WriteLine(fullName.Length);
        Console.WriteLine(firstName);
        Console.WriteLine(lastName);
        
        Console.ReadKey(); 
        
  
        
    }
}