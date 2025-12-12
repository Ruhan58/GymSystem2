using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GymSystem2.Models
{
    public class TrainerTblDTO
    {
        public int TrainerId { get; set; }
        public string TrainerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal Salary { get; set; }

        public int Experience { get; set; }
        public string Image { get; set; }
        public HttpPostedFileBase ImageUpload { get; set; }
        public bool Status { get; set; }
        public DateTime JoiningDate { get; set; }
    }
}