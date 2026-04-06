using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
    public struct BookCode
    {
        public string Section { get; set; }
        public int Number { get; set; }

        public override string ToString()
        {
            return $"{Section}-{Number}";
        }
    }
}
