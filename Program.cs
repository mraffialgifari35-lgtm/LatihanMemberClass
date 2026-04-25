using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass
{
    class Program
    {
        static void Main(string[] args)
        {
            PlaneTicket ticket1 = new PlaneTicket();
            {
                ticket1.Origin = "JOGJA";
                ticket1.Destination = "PKU";
                ticket1.Cost = 100f;
                ticket1.Currency = "USD";
            }
            PlaneTicket ticket2 = new PlaneTicket();
            {
                ticket2.Origin = "JKT";
                ticket2.Destination = "PKU";
                ticket2.Cost = 750000f;
                ticket2.Currency = "IDR";
            }
            ticket1.PrintSummary();
            ticket2.PrintSummary();
        }
    }
}