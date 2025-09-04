using EventTicketingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EventTicketingSystem.Controllers
{
    public class PaymentController
    {
        private static List<Payment> _payments = new List<Payment>();
        private static int _nextPaymentId = 1;

        public Payment RecordPayment(int attendeeId, decimal amount)
        {
            var payment = new Payment
            {
                PaymentId = _nextPaymentId++,
                AttendeeId = attendeeId,
                Amount = amount,
                PaymentDate = DateTime.Now,
                Status = "Completed"
            };
            _payments.Add(payment);
            return payment;
        }

        public decimal GetTotalRevenue()
        {
            return _payments.Sum(p => p.Amount);
        }
    }
}

