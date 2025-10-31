using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database
{
    public class Evento
    {
        private string _Title;
        public string Title
        {
            get => _Title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Il titolo non può essere vuoto.");
                }
                 _Title = value;
            }
        }
        private DateTime _Date;
        public DateTime Date
        {
            get => _Date;
            set
            {
                if (value < DateTime.Today)
                {
                    throw new ArgumentException("La data dell'evento non può essere nel passato.");
                }
                _Date = value;
            }
        }
        private int _MaxCapacity;
        public int MaxCapacity
        {
            get => _MaxCapacity;
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("La capacità massima deve essere un numero positivo.");
                }
                _MaxCapacity = value;
            }
        }
        public int ReservedSeats { get; private set; }

        public Evento(string title, DateTime date, int maxCapacity)
        {
            Title = title;
            Date = date;
            MaxCapacity = maxCapacity;
            ReservedSeats = 0;
        }

        public int ReserveSeat(int Seats)
        {
            if(Seats <= 0)
            {
                throw new ArgumentException("Il numero di posti da prenotare deve essere positivo.");
            }
            if(Seats > MaxCapacity - ReservedSeats)
            {
                throw new InvalidOperationException ("Non ci sono abbastanza posti disponibili per questa prenotazione.");
            }
            if(Date < DateTime.Today)
            {
                throw new InvalidOperationException("Non è possibile prenotare posti per un evento passato.");
            }
            return ReservedSeats += Seats;
        }
        public int CancelReservation(int Seats)
        {
            if(Seats <= 0)
            {
                throw new ArgumentException("Il numero di posti da cancellare deve essere positivo.");
            }
            if(Seats > ReservedSeats)
            {
                throw new InvalidOperationException("Non ci sono abbastanza posti prenotati per questa cancellazione.");
            }
            if(Date < DateTime.Today)
            {
                throw new InvalidOperationException("Non è possibile cancellare prenotazioni per un evento passato.");
            }
            return ReservedSeats -= Seats;
        }
        public override string ToString()
        {
            return $"{Date.ToString("dd/MM/yyyy")} - {Title}";
        }
    }
}        
