using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace GymSystem2.Entity.Modals
{
    [Table("TrainerTbl")]
    public class TrainerTbl
    {
        [Key]
        public int TrainerId { get; set; }
        public string TrainerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public int Experience { get; set; }
        public decimal Salary { get; set; }
        public string Image { get; set; }
        public bool Status { get; set; }
        public DateTime JoiningDate { get; set; }

    }
}