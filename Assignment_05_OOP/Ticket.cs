using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_05_OOP
{
    public abstract class Ticket : IBookable, IPrintable, ICloneable
    {
        public int id { get; set; }
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool isBooked { get; private set; }
    
        public bool book()
        {
            if(isBooked)
            {
                return false;
            }
            isBooked = true;
            return true;
        }
        public bool cancel()
        {
            if(!isBooked)
            {
                return false;
            }
            isBooked = false;
            return true;
        }
        public abstract void Print();
        public abstract object Clone();
    }
}
