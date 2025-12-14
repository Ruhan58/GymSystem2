using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class ExpiredPlanController : Controller
    {

        private readonly ISubscriptionServices _db;
        public ExpiredPlanController()
        {
            _db = new SubscriptionServices();
        }


        // GET: ExpiredPlan
        public async Task<ActionResult> PlanList()
        {
            ViewData["Data"] = await _db.ExpiredPlanDate();
            return View();
        }
    }
}