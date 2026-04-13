// See https://aka.ms/new-console-template for more information
using System;

namespace OopsCSharp
{
    class Program
    {
        static void Main(String[] args)
        {
            //Employee emp = new Employee();
            //emp.Id = 1;
            //emp.Name = "bhagya";
            //emp.Salary = 1000000;
            //emp.Displaydetails();

            // Bank
            BankAccount acc = new BankAccount();
            acc.Deposit(2000);
            acc.DisplayBalance();

            // Methods
            MethodsTask m = new MethodsTask();
            Console.WriteLine("Sum: " + m.AddNumbers(5, 10));
            Console.WriteLine("Is Even: " + m.IsEven(4));
            m.PrintMessage();
            m.DisplayStudent("Bhagya", 95);

            // Access
            AccessTask a = new AccessTask();
            a.Show();

            Child d = new Child();
            d.AccessMethod();

            // Student
            Student s = new Student();
            s.SetData("Bhagya", 90);
            s.Display();

            // Calculator
            Calculator c = new Calculator();
            Console.WriteLine("Add: " + c.Add(2, 3));

            // Car
            Car car = new Car();
            car.Start();

            // Rectangle
            Rectangle r = new Rectangle { Length = 5, Width = 4 };
            Console.WriteLine("Area: " + r.Area());

            // Library
            LibraryBook book = new LibraryBook();
            book.SetTitle("C# Basics");
            book.GetTitle();
        }
    }
}
