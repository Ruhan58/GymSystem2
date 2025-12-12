using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GymSystem2.Models
{
    using System.ComponentModel.DataAnnotations;

    public class MemberShipFormDTO
    {
        public int PlanId { get; set; }

        [Required]
        public string PlanName { get; set; }

        [Required]
        [Range(1, 60)]
        public int DurationInMonths { get; set; }

        [Required]
        [Range(1, 100000)]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public bool Status { get; set; } = true;
    }

}