using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_05_OOP
{
    public static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            foreach(var i in items)
            {
                i.Print();
            }
        }
    }
}
