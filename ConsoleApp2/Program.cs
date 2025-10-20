using System;

namespace myApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string firstName;
            string secondName;
            int age;
            double weight;

            //user input
            Console.WriteLine("Enter your first name:");
            firstName = Console.ReadLine();
            Console.WriteLine("Enter your second name:");
            secondName = Console.ReadLine();
            Console.WriteLine("Enter your age:");
            age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter your weight (in kg):");
            weight = Convert.ToDouble(Console.ReadLine());

            //output
            Console.WriteLine("Your first name is: " + firstName);
            Console.WriteLine("Your second name is: " + secondName);
            Console.WriteLine("Your full name is: " + firstName + " " + secondName);
            Console.WriteLine("Your age " + age + " old");
            Console.WriteLine("Your weight is: " + weight + " kg");

            Console.ReadLine();
        }
    }
   

}