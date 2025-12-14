using GymSystem2.Entity.Modals;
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
    public class ClientLogInController : Controller
    {

        private readonly IUserRegServices _db;
        public ClientLogInController()
        {
            _db = new UserRegServices();
        }


        // GET: ClientLogIn
        public ActionResult LoginForm()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> LoginForm(RegistrationDTO Modal,int id=0)
        {
            var user = await _db.CheckLogIn(new UserTbl
            {
                Email = Modal.Email,
                Password = Modal.PasswordHash
            });

            if (user != null)

            {
                if (id > 0)
                {
                    Session["UserId"] = user.UserId;

                    return RedirectToAction("SubscriptionForm/"+id, "ClientSubscriptionPage");
                }
                else
                {
                    return RedirectToAction("ClientHomePage", "ClientHomePage");
                }
            }
            else
            {
                TempData["msg"] = "Invalid email or password.";
                return View();
            }
        }


    }
}