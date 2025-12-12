using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class ClientHomePageController : Controller
    {

        private readonly IClientSiteHomeServices _db;
        public ClientHomePageController()
        {
            _db = new ClientSiteHomeServices();
        }


        // GET: ClientHomePage
        public async Task<ActionResult> ClientHomePage()
        {
            ViewData["TrainerData"] = await _db.TrainerList();
            ViewData["PlanList"] = await _db.Planlist();
            return View();
        }

    

    }
}