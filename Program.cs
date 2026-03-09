using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Theoratical Questions
            //Q1:
            //1- compostition
            //2- aggergation
            //3- inheritance
            //4- aggerigation
            //5- dependancy
            //Q2:
            //1- yes it can be accessed in different assembly,but not accessable through an object instance 
            //2- protected internalis accessable in the same assembly or another assembly but the protected is accessable in the same assembly only
            //3- sealed key word to a class to prevent it from being inherited and with the method we can use the sealed key word to prevent it from being overridden in the derived class but it can be inherited
            //4-yes we can create an instance from a sealed class becuase it prevents ineritance but not instantiation


            #endregion
            #region Practical Questions


            Cinema cinema = new Cinema("Cairo Cinema");

            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Inception", 120, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200, true,22);
            Ticket t3 = new IMAXTicket("Dune", 180, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("Statistics: ");

            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

            cinema.CloseCinema();


            #endregion



        }
    }
}



