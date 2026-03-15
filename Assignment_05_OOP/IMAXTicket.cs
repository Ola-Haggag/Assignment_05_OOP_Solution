using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_05_OOP
{
    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }
        public override void Print()
        {
            Console.WriteLine("[Ticket #" + id + "]" + MovieName +
               "| IMAX | 3D: " + (Is3D ? "Yes" : "No") +
               "| Price: " + Price + "| After Tax " + (Price * 1.14) +
               "|Booked: " + (isBooked ? "Yes" : "No"));
        }
        public override object Clone()
        {
            return new IMAXTicket
            {
                id = this.id,
                MovieName = this.MovieName,
                Price = this.Price,
                Is3D = this.Is3D,
            };
        }
    }
}
