using ConsoleApp1;
using System.Net.NetworkInformation;
using System.Security.Claims;

 class Program
    {

    #region Q1 
    //Q1 : Consider the following class:
    //////
    //a) Identify at least two problems with this design from an encapsulation perspective.

    //1-Public fields(Owner and Balance)
    //must be private

    //2-The Withdraw method does not check:

    //If the amount is negative

    //If there are sufficient funds
    //The class does not enforce any business rules.
    //////////////////
    //b) Describe how you would fix this class to follow proper encapsulation principles.
    //You do not need to write the full code
    //-----
    //-Change Owner and Balance to private fields.
    //-Provide a public getter for Balance.
    //-Ensure the excess amount is positive.
    //-Prevent exceeding the allowed limit.
    ////////////////////
    //c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
    //-----
    //Breaks encapsulation

    //Encapsulation means hiding internal state and exposing behavior.

    //Public fields expose implementation details directly.




    #endregion

    #region Q02 
    // Q02 : What is the difference between a field and a property in C#?
    // Can a property contain logic? Give an example of a read-only property that returns a calculated value.

    //What is a Field?

    //A field is a variable declared directly inside a class.

    //It stores data.

    //It typically has no built-in logic.

    //It represents the internal state of an object.

    //Example
    private decimal balance;
    ///////////////////
    ///2) What is a Property?

    //A property is a member that provides controlled access to a field.
    ///////////////////////////////////////////////////
    ///Can a property contain logic?

    //Yes.
    //A property can contain validation, calculations, logging, or any other logic inside its get or set accessors.
    //////////////////////////////
    ///Example: Read-Only Calculated Property
    public class Rectangle
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public double Area
        {
            get { return Width * Height; }
        }
    }


    #endregion

    #region Q3
    // a) What is `this[int index]` called? Explain its purpose.
    //this[int index] is called an indexer in C#.

    //What is its purpose?

    //An indexer allows an object to be accessed like an array.

    ///////////
    //b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?

    //This array has valid indexes 0 to 4.

    //So if someone uses index 10:

    //The program will throw

    //The application may crash if the exception is not handled
    //
    //How would you make the indexer safer?
    //You should add bounds checking inside both get and set.
    /////////////////////
    //c) Can a class have more than one indexer? If yes, give an example of when that would be useful.

    //Yes

    //When Would That Be Useful?

    //It is useful when you want to access the same collection in different ways.

    #endregion

    #region Q4
    //a) What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?\

    //The static keyword means that TotalOrders belongs to the class itself, not to any individual instance.
    //There is only one copy of TotalOrders shared among all instances of the Order class.
    //All Order objects access and modify the same TotalOrders variable.

    //How is it different from the Item field?
    //Different objects can have different Item values.

    ////////////////////
    //b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
    // No, a static method cannot access the Item field directly.

    //Why not?

    //Item is an instance field, meaning it belongs to a specific object (instance) of the Order class.
    //A static method belongs to the class itself, not to any instance.
    //Because static methods don’t have access to any particular instance, they cannot directly access instance fields or methods.
    #endregion

    static void Main()
        {
        Cinema cinema = new Cinema();

        Console.WriteLine("===== Ticket Booking =====\n");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Enter data for Ticket {i + 1}:");

            Console.Write("Movie Name: ");
            string movieName = Console.ReadLine();

            Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
            TicketType type = (TicketType)int.Parse(Console.ReadLine());

            Console.Write("Seat Row (A-Z): ");
            char row = char.ToUpper(Console.ReadLine()[0]);

            Console.Write("Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Ticket ticket = new Ticket(movieName, type, new SeatLocation(row, number), price);
            cinema.AddTicket(ticket);

            Console.WriteLine();
        }

        Console.WriteLine("===== All Tickets =====\n");

        for (int i = 0; i < 3; i++)
        {
            Ticket t = cinema[i];
            if (t != null)
            {
                Console.WriteLine(
                    $"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat} | " +
                    $"Price: {t.Price} EGP | After Tax: {t.PriceAfterTax:F1} EGP"
                );
            }
        }

        Console.WriteLine("\n===== Search by Movie =====");
        Console.Write("Enter movie name to search: ");
        string search = Console.ReadLine();

        Ticket found = cinema.GetMovieByName(search);
        if (found != null)
        {
            Console.WriteLine(
                $"Found: Ticket #{found.TicketId} | {found.MovieName} | {found.Type} | Seat: {found.Seat}"
            );
        }
        else
        {
            Console.WriteLine("Movie not found.");
        }

        Console.WriteLine("\n===== Statistics =====");
        Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

        Console.WriteLine("\nBooking Reference 1: " + BookingHelper.GenerateBookingReference());
        Console.WriteLine("Booking Reference 2: " + BookingHelper.GenerateBookingReference());

        double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
        Console.WriteLine($"\nGroup Discount (5 tickets x 80 EGP): {groupTotal} EGP");





    }
       
    }


