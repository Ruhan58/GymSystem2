using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace GymSystem2.Entity.Modals
{
    [Table("GymTimeTableTbl")]
    public class GymTimeTableTbl
    {
        [Key]
        public int TimeTableId { get; set; }
        public string DayName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int TrainerId { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

    }
}