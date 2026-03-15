using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_05_OOP
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess {  get; set; }
        public double fee { get; set; }
        public override void Print()
        {
            Console.WriteLine("[Ticket #" + id + "]" + MovieName +
                "| VIP | Lounge: " + (LoungeAccess ? "yes" : "no") +
                "Fee: " + fee +
                "| Price: " + Price + "| After Tax " + (Price * 1.14) +
                "|Booked: " + (isBooked ? "Yes" : "No"));
        }
        public override object Clone()
        {
            return new VIPTicket
            {
                id = this.id,
                MovieName = this.MovieName,
                LoungeAccess = this.LoungeAccess,
                fee = this.fee,
                Price= this.Price,
            };
        }
    }
}
