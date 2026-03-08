using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_33_OOP03
{
    internal class Ticket
    {
        private static int _totalTickets = 0;

        public string MovieName { get; set; }

        public decimal Price
        {
            get;
            set;
        }

        public int TicketId { get; }

        public decimal PriceAfterTax => Price * 1.14m;

        public Ticket(string movieName, decimal price)
        {
            if (string.IsNullOrEmpty(movieName))
                throw new ArgumentNullException();
            if(price < 0) 
                throw new ArgumentOutOfRangeException();
            MovieName = movieName;
            Price = price;
            TicketId = ++_totalTickets;   
        }

        public static int GetTotalTickets() => _totalTickets;

        public string BookingRef
        {
            get { return $"Booking Ref {TicketId}: BK-{TicketId}"; }
        }

        public override string ToString() =>
            $"[Ticket #{TicketId}] Movie: {MovieName} | " +
            $"Price: {Price} | Price After Tax: {PriceAfterTax}";
    }

    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override string ToString() =>
            base.ToString() + $" | Seat: {SeatNumber}";
    }

    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override string ToString() =>
            base.ToString() +
            $" | Lounge Access: {LoungeAccess} | Service Fee: {ServiceFee}";
    }

  
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, is3D ? price + 30 : price)   
        {
            Is3D = is3D;
        }

        public override string ToString() =>
            base.ToString() + $" | 3D: {Is3D}";
    }

    internal class Cinema
    {
        public string CinemaName { get; set; } = default!;
        private Projector _projector = new Projector();
        private Ticket[] _tickets = new Ticket[20];
        private int _count = 0;

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;

        }

        public void AddTicket(Ticket t)
        {
            if (_count >= _tickets.Length)
            {
                Console.WriteLine("Cinema is full — cannot add more tickets.");
                return;
            }
            _tickets[_count++] = t;
            Console.WriteLine($"Ticket added: {t.MovieName} (ID #{t.TicketId})");
        }

        public void PrintAllTickets()
        {
            Console.WriteLine($"\n===== {CinemaName} — Ticket List =====");
            if (_count == 0)
            {
                Console.WriteLine("No tickets available.");
                return;
            }
            for (int i = 0; i < _count; i++)
                Console.WriteLine($"{i + 1}. {_tickets[i]}");
            Console.WriteLine("======================================");
        }

        public void OpenCinema()
        {
            Console.WriteLine($"\n{CinemaName} is now OPEN");
            _projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine();
            _projector.Stop();
            Console.WriteLine($"\n{CinemaName} is now CLOSED");
        }
    }

    internal class Projector
    {
        public bool IsRunning { get; private set; }

        public void Start()
        {
            IsRunning = true;
            Console.WriteLine("Projector started.");
        }

        public void Stop()
        {
            IsRunning = false;
            Console.WriteLine("Projector stopped.");
        }
    }


    public static class BookingHelper
    {
        private static int _counter = 0;
        public static string CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;
            if (numberOfTickets >= 5)
            {
                total *= 0.90;
            }

            return $"Group Discount({numberOfTickets} tickets * {pricePerTicket}EGP): {total}EGP " +
                $"{(numberOfTickets >= 5 ? "10% appplied" : "")}";
        }
        public static string GenerateBookingReference()
        {
            _counter++;
            return $"BK-{_counter}";
        }
    }
}
