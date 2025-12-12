using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class ClientSiteServicesPageController : Controller
    {

        private readonly IClientSiteHomeServices _db;
        public ClientSiteServicesPageController()
        {
            _db= new ClientSiteHomeServices();
        }

        // GET: ClientServicesPage
        public async Task<ActionResult> ClientServices()
        {
            ViewData["PlanList"] = await _db.Planlist();
            return View();
        }
    }
}