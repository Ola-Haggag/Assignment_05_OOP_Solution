using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_05_OOP
{
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];
        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }
        public void Close()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }
        public void AddTicket(Ticket ticket)
        {
            for(int i = 0; i< tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = ticket;
                    break;
                }
            }
        }
        public void PrintAllTickets()
        {
            foreach(var ticket in tickets)
            {
                if(ticket != null)
                {
                    ticket.Print();
                }
            }
        }
    }
}
