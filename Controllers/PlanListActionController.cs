using GymSystem2.Models;
using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class PlanListActionController : Controller
    {
        private readonly ISubscriptionServices _db;
        public PlanListActionController()
        {
            _db = new SubscriptionServices();
        }

        // GET: PlanListAction
        public async Task<ActionResult> PlanForm(int id =0)
        {
            if(id>0)
            {
                var data = await _db.CatchPlanData(id);
                if(data != null)
                {
                    
                    return View (new SubscriptionTableDTO()
                    {
                        UserName=data.UserName,
                        Email=data.Email,
                    })
                }
            }
           

            return View();
        }
    }
}