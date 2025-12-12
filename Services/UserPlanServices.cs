using GymSystem2.Entity;
using GymSystem2.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace GymSystem2.Services
{
    public interface IUserPlanServices
    {
        Task<List<SubscriptionTableDTO>> PlanData(int Userid);
    }

    public class UserPlanServices : IUserPlanServices, IDisposable
    {

        private readonly EntityDbContext _db;
        public UserPlanServices()
        {
            _db = new EntityDbContext();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<List<SubscriptionTableDTO>> PlanData(int Userid)
        {
            var data = await (from utbl in _db.UserTbls join subtbl in _db.SubscriptionTbls
                             on utbl.UserId equals subtbl.UserId join membershiptbl in _db.MembershipPlanTbls
                             on subtbl.MembershipPlanId equals membershiptbl.PlanId where utbl.UserId == Userid
                             select new SubscriptionTableDTO
                             {
                                 UserName = utbl.FullName,
                                 MembershipPlanName=membershiptbl.PlanName,
                                 Amount=membershiptbl.Price,
                                 StartDate=subtbl.StartDate,
                                 EndDate=subtbl.EndDate
                             }).ToListAsync();

            return data;
        }
    }
}