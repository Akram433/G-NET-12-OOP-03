using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_3
{
    internal class IMAXTicket : Ticket 
    {
        
        public bool Is3D {
            get { return Is3D; }

            set { 
                    if (true)
                    {
                        Price += 30; 
                    }
            }

        }
        public IMAXTicket(string movieName, double price,bool is3D) : base(movieName, price)
        {
            
            Is3D = is3D;
        }


        public override string ToString()
        {
            return base.ToString() +
                $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
        }
    }
}
