using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class SubListAdminController : Controller
    {

        private readonly ISubscriptionServices _db;
        public SubListAdminController()
        {
            _db = new SubscriptionServices();
        }

        // GET: SubListAdmin
        public async Task<ActionResult> SubscriptionList()
        {
            ViewData["data"] = await _db.SubscripAdminSiteData();


            return View();
        }
    }
}