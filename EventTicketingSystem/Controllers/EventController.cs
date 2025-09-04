using EventTicketingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EventTicketingSystem.Controllers
{
    public class EventController
    {
        private static List<Event> _events = new List<Event>();
        private static int _nextEventId = 1;
        public Event CreateEvent(string name, DateTime date, string location, string description, int totalTickets)
        {
            var newEvent = new Event { EventId = _nextEventId++, Name = name, Date = date, Location = location, Description = description, TotalTickets = totalTickets, AvailableTickets = totalTickets };
            _events.Add(newEvent);
            return newEvent;
        }
        public Event? GetEventById(int eventId)
        {
            return _events.FirstOrDefault(e => e.EventId == eventId);
        }
        public List<Event> GetAllEvents()
        {
            return _events;
        }
        public bool UpdateEvent(int eventId, string name, DateTime date, string location, string description, int totalTickets)
        {
            var existingEvent = GetEventById(eventId);
            if (existingEvent != null)
            {
                existingEvent.Name = name;
                existingEvent.Date = date;
                existingEvent.Location = location;
                existingEvent.Description = description;
                existingEvent.TotalTickets = totalTickets;
                return true;
            }
            return false;
        }
        public bool DeleteEvent(int eventId)
        {
            var eventToRemove = GetEventById(eventId);
            if (eventToRemove != null)
            {
                _events.Remove(eventToRemove);
                return true;
            }
            return false;
        }
    }
}
