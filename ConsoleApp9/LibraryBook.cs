using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{

    public class LibraryBook : IBorrowable
    {
        public Book Book { get; set; }

        public bool IsBorrowed = false;

        public void Borrow()
        {
            if (IsBorrowed)
            {
                Console.WriteLine("Already borrowed");
            }
            else
            {
                IsBorrowed = true;
                Console.WriteLine($"{Book.Title} borrowed");
            }
        }

        public void Return()
        {
            if (!IsBorrowed)
            {
                Console.WriteLine("Not borrowed");
            }
            else
            {
                IsBorrowed = false;
                Console.WriteLine($"{Book.Title} returned");
            }
        }
    }

}
