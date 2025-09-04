using EventTicketingSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace EventTicketingSystem.Controllers
{
    public class AttendeeController
    {
        private static List<Attendee> _attendees = new List<Attendee>();
        private static int _nextAttendeeId = 1;

        public Attendee CreateAttendee(string name, string email)
        {
            var attendee = new Attendee
            {
                AttendeeId = _nextAttendeeId++,
                Name = name,
                Email = email
            };
            _attendees.Add(attendee);
            return attendee;
        }

        public List<Attendee> GetAllAttendees()
        {
            return _attendees;
        }
    }
}

