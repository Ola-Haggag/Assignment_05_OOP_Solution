using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_05_OOP
{
    public class StandardTicket : Ticket
    {
        public string Seat {  get; set; }
        public override void Print()
        {
            Console.WriteLine("[Ticket #" + id + "]" + MovieName +
                "| Standard | Seat: " + Seat + 
                "| Price: " + Price + "| After Tax " + (Price * 1.14) +
                "|Booked: " + (isBooked ? "Yes" : "No"));
        }
        public override object Clone()
        {
            return new StandardTicket 
            {
                id = this.id,
                MovieName = this.MovieName,
                Price = this.Price,
                Seat = this.Seat,
            };
        }
    }
}
