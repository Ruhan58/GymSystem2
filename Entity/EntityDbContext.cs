using GymSystem2.Entity.Modals;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace GymSystem2.Entity
{
    public class EntityDbContext : DbContext
    {
        public EntityDbContext() : base("dbcon")
        {
            
        }
        public DbSet<MembershipPlanTbl> MembershipPlanTbls { get; set; }
        public DbSet<TrainerTbl> TrainerTbls { get; set; }
        public DbSet<GymTimeTableTbl> GymTimeTableTbls { get; set; }
        public DbSet<UserTbl> UserTbls { get; set; }

        public DbSet<SubscriptionTbl> SubscriptionTbls { get; set; }
    }
}