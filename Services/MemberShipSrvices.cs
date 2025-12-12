using GymSystem2.Entity;
using GymSystem2.Entity.Modals;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;

namespace GymSystem2.Services
{
    public interface IMemberShipSrvices
    {
        Task<string> AddMembershipplan(MembershipPlanTbl Modal);
        Task<string> UpdateMembershipplan(int PlanId,MembershipPlanTbl Modal);
        Task<string> DeleteMembershipplan(int PlanId);
        Task<MembershipPlanTbl> GetMembershipplanData(int PlanId);
        Task<List<MembershipPlanTbl>> GetMembershipplanList();
    }

    public class MemberShipSrvices : IMemberShipSrvices, IDisposable
    {
        private readonly EntityDbContext _db;
        public MemberShipSrvices()
        {
            _db = new EntityDbContext();
        }

        public async Task<string> AddMembershipplan(MembershipPlanTbl Modal)
        {
            try
            {
                if (Modal == null)
                {
                    return "Modal Are Null";
                }
                var Exists = await _db.MembershipPlanTbls.Where(m=>m.PlanName == Modal.PlanName).FirstOrDefaultAsync();
                if(Exists!=null)
                {
                    return "Plan Name Already Exists";
                }
                _db.MembershipPlanTbls.Add(Modal);
                int row = await _db.SaveChangesAsync();
                if(row>0)
                {
                    return "Plan Are Added Successfully";
                }
                else
                {
                    return "Failed to Add Membership Plan";
                }
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public async Task<string> DeleteMembershipplan(int PlanId)
        {
            try
            {
                if (PlanId == null)
                {
                    return "Id Are Null";
                }

                var data = await _db.MembershipPlanTbls.FindAsync(PlanId);

                if(data== null)
                {
                    return "Data Are Not Found";
                }
                _db.MembershipPlanTbls.Remove(data);
                
                int row = await _db.SaveChangesAsync();
                if (row > 0)
                {
                    return "Plan Are Added Successfully";
                }
                else
                {
                    return "Failed to Add Membership Plan";
                }
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public void Dispose()
        {
           GC.SuppressFinalize(this);
        }

        public async Task<MembershipPlanTbl> GetMembershipplanData(int PlanId)
        {
            return await _db.MembershipPlanTbls.FindAsync(PlanId);
        }

        public async Task<List<MembershipPlanTbl>> GetMembershipplanList()
        {
            return await _db.MembershipPlanTbls.ToListAsync();
        }

        public async Task<string> UpdateMembershipplan(int PlanId, MembershipPlanTbl Modal)
        {
            try
            {
                if (Modal == null)
                {
                    return "Modal Are Null";
                }
                if(PlanId == null)
                {
                    return "Id Are Null";
                }
                var Exists = await _db.MembershipPlanTbls.Where(m => m.PlanName == Modal.PlanName).FirstOrDefaultAsync();
                if (Exists != null)
                {
                    return "Plan Name Already Exists";
                }
                var data = await _db.MembershipPlanTbls.FindAsync(PlanId);
                if(data == null)
                {
                    return "Data Are Not Found";
                }
                data.PlanName = Modal.PlanName;
                data.Status = Modal.Status;
                data.Price = Modal.Price;
                data.DurationInMonths = Modal.DurationInMonths;
                data.Description = Modal.Description;
                int row = await _db.SaveChangesAsync();
                if (row > 0)
                {
                    return "Plan Updated Successfully";
                }
                else
                {
                    return "Failed to Add Membership Plan";
                }
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }
    }
}