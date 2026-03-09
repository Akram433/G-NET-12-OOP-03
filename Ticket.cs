using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_3
{
   
    

        enum TicketType
        {
            Standard,
            VIP,
            IMAX
        }


        struct Seat
        {
            public char Row;
            public int Number;

            public Seat(char row, int number)
            {
                Row = row;
                Number = number;
            }

            public override string ToString()
            {
                return $"{Row}{Number}";
            }
        }









        internal class Ticket
        {
            private string movieName;
            public TicketType Type;
            public Seat Seat;

            private double price;
            private static int ticketCounter = 0;

            public int TicketId
            {
            get { return TicketId; }
            set { TicketId = ticketCounter; }
            }
            public string MovieName
            {

                get { return movieName; }
                set
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        movieName = value;
                    }
                    else
                    {
                        movieName = "invalid name";
                    }
                }



            }
            public double Price
            {
                get { return price; }
                set
                {
                    if (value >= 0)
                    {
                        price = value;
                    }
                    else
                    {
                        price = 0;
                    }
                }
            }
            public double PriceAfterTax { get { return price * 14 / 100; } }


            public static int GetTotalTickets()
            {
                return ticketCounter;
            }

            


          

            public Ticket(string movieName,double price)
             {
            MovieName = movieName;
            Price = price;
            ticketCounter++;
             }

            public double CalcTotal(double taxPercent)
            {
                return Price + (Price * taxPercent / 100);
            }

            public void ApplyDiscount(ref double discountAmount)
            {
                if (discountAmount > 0 && discountAmount <= Price)
                {
                    Price -= discountAmount;
                    discountAmount = 0;
                }
            }

            public void PrintTicket(double tax)
            {
                Console.WriteLine($"Movie    : {MovieName}");
                Console.WriteLine($"Type     : {Type}");
                Console.WriteLine($"Seat     : {Seat}");
                Console.WriteLine($"Price    : {Price:0.00}");
                Console.WriteLine($"Total ({tax}% tax) : {CalcTotal(tax):0.00}");
            }

            public override string ToString()  { 

                return $"Ticket for {MovieName} - {Type} - Seat: {Seat} - Price: {Price:0.00}";
        }

        }
}
