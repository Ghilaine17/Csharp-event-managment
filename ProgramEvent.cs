using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database
{
    internal class ProgramEvent
    {
        public string Title { get; set; }
        public List<Evento> Events { get; set; }

        public ProgramEvent(string Title)
        {
            this.Title = Title;
            this.Events = new List<Evento>();
        }
        public void AddEvent(Evento newEvent)
        {
            this.Events.Add(newEvent);
        }
        public List<Evento> GetEventsDate(DateTime date)
        {
            List<Evento> eventsOnDate = new List<Evento>();
            foreach (var evento in Events)
            {
                if (evento.Date.Date == date.Date)
                    eventsOnDate.Add(evento);

            }
            return eventsOnDate;

        }
        public static string GetEventText(List<Evento> events)
        {
            string result = "";
            foreach (var evento in events)
            {
                result += $"{evento.ToString()}{Environment.NewLine}";
            }
            return result;
        }
        public int GetEventCount()
        {
            return this.Events.Count;
        }
        public void ClearEvents()
        {
            Events.Clear();
        }
        public static string EventStamp(List<Evento> events)
        {
            if (events != null && events.Count == 0)
            {
                return "Nessun evento disponibile.";
            }
            string result = string.Join("\n", events.Select(e => $"{e.Date.ToString("dd/mm/yyyy")} - {e.Title}"));
            return result;
        }
        public string GetTitleandEvents()
        {
            return $"{this.Title}{Environment.NewLine}{ProgramEvent.GetEventText(this.Events)}";
        }
    }
}
