using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace GymSystem2.Entity.Modals
{
    [Table("MembershipPlanTbl")]
    public class MembershipPlanTbl
    {
        [Key]
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public int DurationInMonths { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
    }
}