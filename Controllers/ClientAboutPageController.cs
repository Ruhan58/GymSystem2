using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class ClientAboutPageController : Controller
    {

        private readonly IClientSiteHomeServices _db;
        public ClientAboutPageController()
        {
            _db = new ClientSiteHomeServices();
        }

        // GET: ClientAboutPage
        public async Task<ActionResult> AboutPage()
        {
            ViewData["trainerlist"] = await _db.TrainerList();
            return View();
        }
    }
}