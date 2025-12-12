using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class ClientClassPageController : Controller
    {
        private readonly IGymTimeTableServices _db;
        public ClientClassPageController()
        {
            _db = new GymTimeTableServices();
        }

        // GET: ClientClassPage
        public async Task<ActionResult> ClassHomePage()
        {

            ViewData["TimeList"] = await _db.GetAllGymTimeData();

            return View();
        }
    }
}