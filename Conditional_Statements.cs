//Practice 01.1:
using System;

class Program
{
    static void Main()
    {
        Console.Write("Please Enter Your Number to Check if its even: ");
        int number = Convert.ToInt32(Console.ReadLine());
        if (number % 2 == 0)
        {
            Console.WriteLine("This Number ({0}) is Even",number); 
        }
    }
};

//Practice 01.2:
class Program
{
    static void Main()
    {
        Console.Write("Enter Your Number: ");
        int number = Convert.ToInt32(Console.ReadLine());
        if (number == 0)
        {
            Console.WriteLine("this number is zero");
        }
        else if (number > 0)
        {
            Console.WriteLine("{0} is positive", number);
        }
        else
        {
            Console.WriteLine("{0} is negative", number);
        }
    }
}
//Practice 01.3:
class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter your Income: ");
        float income = Convert.ToSingle(Console.ReadLine());
        if (age >= 25 && age <= 35 && income > 50000)
        {
            Console.WriteLine("You are a young professional.");
        }
        else if (age >= 36 && age <= 55 && income > 70000)
        {
            Console.WriteLine("You are a middle aged professional.");
        }
        else if (age >= 56 && income < 30000)
        {
            Console.WriteLine("You are a senior citizen.");
        }
        else
        {
            Console.WriteLine("You are others");
        }
    }
}
//Practice 01.4:
class Program
{
    static void Main()
    {
        Console.Write("Enter your exam score: ");
        int score = Convert.ToInt32(Console.ReadLine());
        string result = (score >= 50) ? "You have passed" : "You have failed";
        Console.WriteLine(result);
    }
}

//Practice 01.5:
class Program
{
    static void Main()
    {
        Console.Write("Type: A to compute area, P to compute perimeter, and X to exit the application: ");
        string letter = Console.ReadLine();
        switch (letter)
        {
            case "A":
                Console.Write("Enter the radius of your circle: ");
                double rad = Convert.ToDouble(Console.ReadLine());
                double area = 3.14 * Math.Pow(rad,2);
                Console.WriteLine("The area of your circle is {0}", area);
                break;
            case "P" or "p":
                Console.Write("Enter your radius: ");
                double rad = Convert.ToDouble(Console.ReadLine());
                double perimeter = 2*3.14*rad;
                Console.WriteLine("The perimeter is: {0}",rad);
                break;
            case "X" or "x":
                Console.WriteLine("You have exited.");
                break;
        }
    }
}



