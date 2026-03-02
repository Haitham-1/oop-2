using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public enum TicketType
    {
        Standard = 0,
        VIP = 1,
        IMAX = 2
    }

    public struct SeatLocation
    {
        public char Row { get; }
        public int Number { get; }

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}-{Number}";
        }
    }

    public class Ticket
    {
        // static field
        private static int ticketCounter = 0;

        // instance fields
        private string movieName;
        private double price;

        // properties
        public int TicketId { get; }

        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax
        {
            get => Price * 1.14;
        }

        // constructor
        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        // static method
        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }
    /////////////////////
    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        // indexer
        public Ticket this[int index]
        {
            get
            {
                if (index < 0 || index >= tickets.Length)
                    return null;
                return tickets[index];
            }
            set
            {
                if (index < 0 || index >= tickets.Length)
                    return;
                tickets[index] = value;
            }
        }

        public Ticket GetMovieByName(string movieName)
        {
            foreach (var t in tickets)
            {
                if (t != null && t.MovieName == movieName)
                    return t;
            }
            return null;
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
    }
    //////////////////
    public static class BookingHelper
    {
        private static int bookingCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                total *= 0.9; // 10% discount

            return total;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }
    //public enum TicketType
    //{
    //    Standard = 0,
    //    VIP = 1,
    //    IMAX = 2
    //}

    //public struct Seat
    //{
    //    public char Row;
    //    public int Number;

    //    public Seat(char row, int number)
    //    {
    //        Row = row;
    //        Number = number;
    //    }

    //    public override string ToString()
    //    {
    //        return $"{Row}{Number}";
    //    }
    //}

    //public class Ticket
    //{
    //    public string MovieName;
    //    public TicketType Type;
    //    public Seat Seat;
    //    private double Price;

    //    // Main constructor
    //    public Ticket(string movieName, TicketType type, Seat seat, double price)
    //    {
    //        MovieName = movieName;
    //        Type = type;
    //        Seat = seat;
    //        Price = price;
    //    }

    //    // Constructor with default values
    //    public Ticket(string movieName)
    //        : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
    //    {
    //    }

    //    // Calculate total after tax (without changing original price)
    //    public double CalcTotal(double taxPercent)
    //    {
    //        return Price + (Price * taxPercent / 100);
    //    }

    //    // Apply discount
    //    public void ApplyDiscount(ref double discountAmount)
    //    {
    //        if (discountAmount > 0 && discountAmount <= Price)
    //        {
    //            Price -= discountAmount;
    //            discountAmount = 0;
    //        }
    //    }

    //    // Print ticket
    //    public void PrintTicket(double taxPercent)
    //    {
    //        Console.WriteLine("===== Ticket Info =====");
    //        Console.WriteLine($"Movie   : {MovieName}");
    //        Console.WriteLine($"Type    : {Type}");
    //        Console.WriteLine($"Seat    : {Seat}");
    //        Console.WriteLine($"Price   : {Price:F2}");
    //        Console.WriteLine($"Total ({taxPercent}% tax) : {CalcTotal(taxPercent):F2}");
    //    }
    //}
}
