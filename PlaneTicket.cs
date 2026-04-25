using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass

{
    internal class PlaneTicket
    {
        private string _Origin;
        private string _Destination;
        private float _Cost;
        private string _Currency;

        public string Origin
        {
            get { return _Origin; }
            set { _Origin = value; }
        }
        public string Destination
        {
            get { return _Destination; }
            set { _Destination = value; }
        }
        public float Cost
        {
            get { return _Cost; }
            set { _Cost = value; }
        }
        public string Currency
        {
            get { return _Currency; }
            set { _Currency = value; }
        }

        public void PrintSummary()
        {
            Console.WriteLine($"Origin : {Origin}");
            Console.WriteLine($"Destination : {Destination}");
            Console.WriteLine($"Cost : {Cost} ({Currency})");

            if (Currency == "USD")
            {
                float rupiah = Cost * 15000f;
                Console.WriteLine($"Convert to Rupiah : {rupiah}");
            }
            else if (Currency == "IDR")
            {
                float dollar = Cost / 15000f;
                Console.WriteLine($"Convert to Dollar : {dollar}");
            }
            Console.WriteLine();
        }
    }
}