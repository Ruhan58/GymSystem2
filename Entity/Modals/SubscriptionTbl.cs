using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace GymSystem2.Entity.Modals
{
    [Table("SubscriptionTbl")]
    public class SubscriptionTbl
    {
        [Key]
        public int SubscriptionId { get; set; }
        public int UserId { get; set; }
        public int MembershipPlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public bool Status { get; set; }
    }
}