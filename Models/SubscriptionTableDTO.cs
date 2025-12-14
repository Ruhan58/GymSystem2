using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GymSystem2.Models
{
    public class SubscriptionTableDTO
    {
        public int SubscriptionId { get; set; }
        public int UserId  { get; set; }
        public string UserName { get; set; }
        public int MembershipPlanId { get; set; }
        public string MembershipPlanName { get;set; }
        public string Email { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? StartDate { get; set; }
        public int DurationMonth { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public bool Status { get; set; }
        public string Address { get; set; }
        public string  Contact { get; set; }
    }
}