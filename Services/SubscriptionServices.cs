using GymSystem2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using GymSystem2.Entity.Modals;
using GymSystem2.Entity;
using System.Data.Entity;

namespace GymSystem2.Services
{
    public interface ISubscriptionServices
    {
        Task<MembershipPlanTbl> GetPlanData(int planid);
        Task<UserTbl> GetUserData(int userid);

        Task<List<SubscriptionTableDTO>> SubscripAdminSiteData();

        Task<string> AddSubsciption(SubscriptionTbl Modal);

    }

    public class SubscriptionServices : ISubscriptionServices,IDisposable
    {
        private readonly EntityDbContext _db;
        public SubscriptionServices()
        {
            _db = new EntityDbContext();
        }

        public async Task<string> AddSubsciption(SubscriptionTbl Modal)
        {
           if(Modal==null)
            {
                return "Modal Are Null";
            }
            _db.SubscriptionTbls.Add(Modal);
            int row = await _db.SaveChangesAsync();
            if(row>0)
            {
                return "Congratulations,You Buy The Plan";
            }
            else
            {
                return "Some Thing Wrong";
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<MembershipPlanTbl> GetPlanData(int planid)
        {
            return await _db.MembershipPlanTbls.FindAsync(planid);
        }

        public async Task<UserTbl> GetUserData(int userid)
        {
            return await _db.UserTbls.FindAsync(userid);
        }

        public async Task<List<SubscriptionTableDTO>> SubscripAdminSiteData()
        {
            var data = await (from utbl in _db.UserTbls
                              join subtbl in _db.SubscriptionTbls
                             on utbl.UserId equals subtbl.UserId
                              join membtbl in _db.MembershipPlanTbls
                             on subtbl.SubscriptionId equals membtbl.PlanId
                              select new SubscriptionTableDTO
                              {
                                  DurationMonth=membtbl.DurationInMonths,
                                  UserName = utbl.FullName,
                                  Address = utbl.Address,
                                  Contact = utbl.Phone,
                                  MembershipPlanName = membtbl.PlanName,
                                  Amount = subtbl.Amount,
                                  StartDate = subtbl.StartDate,
                                  EndDate = subtbl.EndDate,
                              }).ToListAsync();
            return data;
        }
    }
}