using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_3
{
    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }
        public VIPTicket(string movieName, double price, bool loungeAccess, decimal serviceFee) : base(movieName, price)
        {

            LoungeAccess = loungeAccess;
            ServiceFee = serviceFee;
        }

        public override string ToString()
        {
            return base.ToString() +
                $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
        }
    }
}


