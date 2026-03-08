namespace G_NET_33_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region A1
            //a- The type of the relationship is a Composition
            //b- The type of the relationship is Association
            //c- The type of the relationship is Inheritance
            //d- The type of the relationship is Aggregation
            //e- The type of the relationship is Dependency
            #endregion

            #region A2
            //a- Yes child class in different assembly can access, but the instance object
            //   can't access it.
            //b- The difference is that private protected must be derived child and same assembly
            //   the protected internal can be accessed by derived child or same assembly.
            //c- Sealed for class is to prevent inheritance. but for method it for preventing overriding.
            //d- Yes, we can because sealed only prevent inheritance not creating new objects.
            #endregion

            #region A3
            var cinema = new Cinema("Galaxy");
            cinema.OpenCinema();

            var standard = new StandardTicket("Inception", 100m, "A2");
            var vip = new VIPTicket("Avengers", 200m, true);
            var imax = new IMAXTicket("Dexter", 300m, true);

            cinema.AddTicket(vip);
            cinema.AddTicket(standard);
            cinema.AddTicket(imax);

            cinema.PrintAllTickets();

            Console.WriteLine($"\nTotal Tickets: {Ticket.GetTotalTickets()}");

            for (int i = 0; i < Ticket.GetTotalTickets(); i++)
            {
                Console.WriteLine($"Book Reference {i+1}: {BookingHelper.GenerateBookingReference()}");
            }

            string result = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine(result);
            cinema.CloseCinema();

            #endregion
        }
    }
}
