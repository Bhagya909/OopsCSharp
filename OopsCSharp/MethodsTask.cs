using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsCSharp
{
    internal class MethodsTask
    {
        public int AddNumbers(int a, int b)
        {
            return a + b;
        }

        public bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        public void PrintMessage()
        {
            Console.WriteLine("Welcome to C# Programming!");
        }

        public void DisplayStudent(string name, int marks)
        {
            Console.WriteLine($"Name: {name}, Marks: {marks}");
        }

        // Method Overloading
        public int Multiply(int a, int b)
        {
            return a * b;
        }

        public int Multiply(int a, int b, int c)
        {
            return a * b * c;
        }
    }
}
