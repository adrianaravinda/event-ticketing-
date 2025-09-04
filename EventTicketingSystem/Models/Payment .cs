using System;

namespace EventTicketingSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int AttendeeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = string.Empty; 
    }
}