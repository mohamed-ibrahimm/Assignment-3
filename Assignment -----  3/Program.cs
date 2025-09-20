using System;

namespace ConsoleApp1
{
    internal class Program
    {
        public static void RunAssignmentPart1()
        {
            Console.Write("Enter a number (Part 1): ");
            string input = Console.ReadLine();
            int number = int.Parse(input);
            Console.WriteLine("You entered: " + number);
        }

        public static void RunAssignmentPart2()
        {
            string text = "12345abc";
            if (int.TryParse(text, out int number))
            {
                Console.WriteLine("The number is " + number);
            }
            else
            {
                Console.WriteLine("The string contains non-numeric characters. Cannot convert.");
            }
        }

        public static void RunAssignmentPart3()
        {
            double num1 = 10.5;
            double num2 = 3.2;

            double sum = num1 + num2;
            double difference = num1 - num2;
            double product = num1 * num2;
            double quotient = num1 / num2;

            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Difference: " + difference);
            Console.WriteLine("Product: " + product);
            Console.WriteLine("Quotient: " + quotient);
        }
        public static void RunAssignmentPart4()
        {
            string text = "Hello, Mohamed!";
            string part = text.Substring(7, 7);
            Console.WriteLine("Extracted part: " + part);
        }

        public static void RunAssignmentPart5()
        {
            int a = 5;
            int b = a;
            Console.WriteLine("Before Change: ");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            b = 10;
            Console.WriteLine("After Change: ");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
        }
        class Person
        {
            public string Name;
        }
        public static void RunAssignmentPart6()

        {
            Person person1 = new Person();
            person1.Name = "Mohamed";

            Person person2 = person1;

            Console.WriteLine("Before change:");
            Console.WriteLine("person1 name: " + person1.Name);
            Console.WriteLine("person2 name: " + person2.Name);

            person2.Name = "Ahmed";

            Console.WriteLine("After change:");
            Console.WriteLine("person1 name: " + person1.Name);
            Console.WriteLine("person2 name: " + person2.Name);
        }
        public static void RunAssignmentPart7()
        {
            string firstName = "Mohamed";
            string lastName = "Ibrahim";
            string fullName = firstName + " " + lastName;
            Console.WriteLine("Full Name: " + fullName);
        }
        public static void RunAssignmentPart8()
        {
            Console.WriteLine("Enter principal amount: ");
            double principal = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter annual interest rate (in %): ");
            double rate = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter time (in years): ");
            double time = double.Parse(Console.ReadLine());

            double simpleInterest = (principal * rate * time) / 100;

            Console.WriteLine("Simple Interest: " + simpleInterest);

        }

        public static void RunAssignmentPart9()
        {
            Console.WriteLine("Enter weight in kilograms: ");
            double weight = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter height in meters: ");
            double height = double.Parse(Console.ReadLine());

            double bmi = weight / (height * height);
            Console.WriteLine("Your BMI is: " + bmi);

        }

        public static void RunAssignmentPart10()
        {
            Console.Write("Enter the temperature in Celsius: ");
            double temp = double.Parse(Console.ReadLine());

            string result = (temp < 10) ? "Just Cold" :
                      (temp > 30) ? "Just Hot" :
                      "Just Good";

            Console.WriteLine("Temperature status: " + result);


        }
        public static void RunAssignmentPart11()
        {
            Console.Write("Enter day: ");
            int day = int.Parse(Console.ReadLine());

            Console.Write("Enter month: ");
            int month = int.Parse(Console.ReadLine());

            Console.Write("Enter year: ");
            int year = int.Parse(Console.ReadLine());

            Console.WriteLine($"Today's date : {day} , {month} , {year}");
            Console.WriteLine($"Today's date : {day} / {month} / {year}");
            Console.WriteLine($"Today's date : {day} - {month} - {year}");
        }

        static void Main(string[] args)
        {
            RunAssignmentPart11();
        }
    }
}

//  Question 12 ------> C)  The event is on 06/14/2024
//  Question 13 ------> F)  A value 1 will be assigned to d
//  Question 14 ------> D)  6 1
//  Question 15 ------> D)  7 7