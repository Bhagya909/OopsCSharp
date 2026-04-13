using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsCSharp
{
    internal class LibraryBook
    {
        private string title;

        public void SetTitle(string t)
        {
            title = t;
        }

        public void GetTitle()
        {
            Console.WriteLine("Book: " + title);
        }
    }
}
