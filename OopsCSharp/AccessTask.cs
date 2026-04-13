using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsCSharp
{
    internal class AccessTask
    {
        private int secret = 100;  // private field

        public void Show()
        {
            Console.WriteLine("Secret value: " + secret);
        }

    }
}
