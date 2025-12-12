using GymSystem2.Entity;
using GymSystem2.Entity.Modals;
using GymSystem2.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace GymSystem2.Services
{


    public interface IClientSiteHomeServices
    {
        Task<List<TrainerTbl>> TrainerList();

        Task<List<MembershipPlanTbl>> Planlist();
    }

    public class ClientSiteHomeServices : IClientSiteHomeServices, IDisposable
    {
        private readonly EntityDbContext _db;
        public ClientSiteHomeServices()
        {
            _db = new EntityDbContext();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<List<MembershipPlanTbl>> Planlist()
        {
            return await _db.MembershipPlanTbls.ToListAsync();
        }

        public async Task<List<TrainerTbl>> TrainerList()
        {
            var data = await _db.TrainerTbls.ToListAsync();
            return data;

        }
    }
}