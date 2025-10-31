using System.Linq.Expressions;

namespace Database;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
           
            Console.WriteLine("Inserisci il titolo del programma");
            string programTitle = Console.ReadLine();
            ProgramEvent program = new ProgramEvent(programTitle);
            int numberOfEvents = GetFromInput("Quanti eventi vuoi aggiungere al programma?");
            while (program.GetEventCount() < numberOfEvents)
            {
                try
                {
                    var evento = CreateEvent();
                    program.AddEvent(evento);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            Console.WriteLine($"Numero eventi: {program.GetEventCount()}");
            Console.WriteLine(program.GetTitleandEvents());

            var date = GetDateFromInput("Inserisci la data per ricercare gli eventi");
            var eventsInDate = program.GetEventsDate(date);
            Console.WriteLine(ProgramEvent.GetEventText(eventsInDate));

            program.ClearEvents();

        }
        catch (Exception e) 
        { 
            Console.WriteLine(e.Message); 
        }



    }
    private static Evento CreateEvent()
    {
        Console.WriteLine("Inserisci il titolo dell'evento:");
        string title = Console.ReadLine();

        DateTime date = GetDateFromInput("Inserisci data evento");

        int numberMaxSeats = GetFromInput("Inserisci la capacità massima dell'evento");

        Evento evento = new Evento(title, date, numberMaxSeats);

        int seatsToReserve = GetFromInput("Per quante persone vuoi prenotare?");
        evento.ReserveSeat(seatsToReserve);

        Console.WriteLine($"Posti {evento.ReservedSeats}/{evento.MaxCapacity}");
        string input = "";
        while (input != "no")
        {
            Console.WriteLine("Vuoi cancellare una prenotazione? (si/no)");
            input = Console.ReadLine();
            if (input == "si")
            {
                int seatsToCancel = GetFromInput("Quante prenotazioni vuoi cancellare?");
                evento.CancelReservation(seatsToCancel);
                Console.WriteLine($"Posti {evento.ReservedSeats}/{evento.MaxCapacity}");
            }
        }
        return evento;
    } 
    private static int GetFromInput( string displayText)
    {
        string numberMaxSeatsInput = "";
        int numberMaxSeats = default;
        while (int.TryParse(numberMaxSeatsInput, out numberMaxSeats) == false)
        {
            Console.WriteLine(displayText);
            numberMaxSeatsInput = Console.ReadLine();
        }
        return numberMaxSeats;
    }
    public static DateTime GetDateFromInput(string displayText)
    {
        DateTime date = default;
        string dateInput = "";
        while (DateTime.TryParse(dateInput, out date) == false)
        {
            Console.WriteLine(displayText);
            dateInput = Console.ReadLine();
        }
        return date;
    }

}

