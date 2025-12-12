using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class UserPlanController : Controller
    {
        private readonly IUserPlanServices _db;
        public UserPlanController()
        {
            _db=new  UserPlanServices();    
        }

        // GET: UserPlan
        public async Task<ActionResult> PlanList()
        {
            if (Session["UserId"] != null)
            {
                ViewData["Data"] = await _db.PlanData(Convert.ToInt32(Session["UserId"]));
            }
            else
            {
                TempData["msg"] = "Please Login First";
            }

                return View();
        }
    }
}