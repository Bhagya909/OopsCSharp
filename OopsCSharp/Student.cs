using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsCSharp
{
    internal class Student
    {
        private string name;
        private int marks;

        public void SetData(string n, int m)
        {
            name = n;
            marks = m;
        }

        public void Display()
        {
            Console.WriteLine($"Name: {name}, Marks: {marks}");
        }
    }
}
