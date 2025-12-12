using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class ClientTeamPageController : Controller
    {
        private readonly ITrainerServices _db;
        public ClientTeamPageController()
        {
            _db = new TrainerServices();    
        }

        // GET: ClientTeamPage
        public async Task<ActionResult> OurTeam()
        {
            ViewData["TrainerData"] = await _db.GetTrainerList();
            return View();
        }
    }
}