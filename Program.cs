#region part02
/*
using System;
using System.Collections.Generic;


public class Ticket
{
    public int TicketId { get; set; }
    public string MovieName { get; set; }
    public decimal Price { get; set; }
    public decimal TaxRate { get; set; } = 0.14m; 

    public decimal PriceAfterTax => Price * (1 + TaxRate);

    
    public virtual void PrintTicket()
    {
        Console.Write($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
    }
}


public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"\n  Seat: {SeatNumber}");
    }
}


public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; set; }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"\n  Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
    }
}


public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"\n  IMAX 3D: {(Is3D ? "Yes" : "No")}");
    }
}


public class Cinema
{
    private List<Ticket> tickets = new List<Ticket>();

    public void Open()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        Console.WriteLine("Projector started.\n");
    }

    public void AddTicket(Ticket t) => tickets.Add(t);

    public void PrintAllTickets()
    {
        Console.WriteLine("========== All Tickets ==========");
        foreach (var ticket in tickets)
        {
            ticket.PrintTicket();
        }
        Console.WriteLine();
    }

    public void Close()
    {
        Console.WriteLine("========== Cinema Closed ==========");
    }
}

class Program
{
   
    public static void ProcessTicket(Ticket t)
    {
        Console.WriteLine("========== Process Single Ticket ==========");
        t.PrintTicket();
    }

    static void Main(string[] args)
    {
     
        Cinema myCinema = new Cinema();
        myCinema.Open();

      
        StandardTicket t1 = new StandardTicket
        {
            TicketId = 1,
            MovieName = "7 Dogs",
            Price = 150,
            SeatNumber = "A-12"
        };

        VIPTicket t2 = new VIPTicket
        {
            TicketId = 2,
            MovieName = "Fast & Furious",
            Price = 250,
            LoungeAccess = true,
            ServiceFee = 60
        };

        IMAXTicket t3 = new IMAXTicket
        {
            TicketId = 3,
            MovieName = "Welad Rezk",
            Price = 200,
            Is3D = true
        };


        myCinema.AddTicket(t1);
        myCinema.AddTicket(t2);
        myCinema.AddTicket(t3);
        myCinema.PrintAllTickets();

       
        ProcessTicket(t3);

        
        Console.WriteLine();
        myCinema.Close();
    }
}*/
#endregion
#region part01
#region question01
//Static Binding : This occurs when the compiler matches a function call with the correct function definition
//Dynamic Binding : This occurs when the compiler cannot determine which method to call
#endregion
#region question02
//Method Overloading: This involves creating multiple methods in the same class with the same name but different parameters
//Method Overriding: This involves creating a new implementation of a method in a derived class that already exists in the base class
#endregion
#region question03
//virtual
//base
//override
#endregion
#endregion