using System.Collections.Generic;

namespace EventTicketingSystem.Models
{
    public class Attendee
    {
        public int AttendeeId { get; set; }
        public string Name { get; set; } = string.Empty; 
        public string Email { get; set; } = string.Empty;
        public List<int> PurchasedTicketIds { get; set; } = new List<int>();
    }
}