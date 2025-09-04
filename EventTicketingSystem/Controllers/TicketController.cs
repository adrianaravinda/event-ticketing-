using EventTicketingSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace EventTicketingSystem.Controllers
{
    public class TicketController
    {
        private static List<Ticket> _tickets = new List<Ticket>();
        private static int _nextTicketId = 1;

        public Ticket CreateTicketType(int eventId, string type, decimal price)
        {
            var ticket = new Ticket
            {
                TicketId = _nextTicketId++,
                EventId = eventId,
                TicketType = type,
                Price = price
            };
            _tickets.Add(ticket);
            return ticket;
        }

        public List<Ticket> GetTicketsForEvent(int eventId)
        {
            return _tickets.Where(t => t.EventId == eventId).ToList();
        }

        public int GetTotalTicketsSold()
        {
            return _tickets.Count;
        }
    }
}

