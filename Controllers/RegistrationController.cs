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
    public class RegistrationController : Controller
    {

        private readonly IUserRegServices _db;
        public RegistrationController()
        {
            _db=new UserRegServices();
        }

        // GET: Registration
        public ActionResult RegForm()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> RegForm(RegistrationDTO Modal)
        {

            if(Modal!=null)
            {
                string msg = await _db.AddUser(new UserTbl()
                {


        FullName=Modal.FullName,
                    Email=Modal.Email,
                    Password=Modal.PasswordHash,
                    Phone=Modal.Phone,
                    Gender=Modal.Gender,
                    DOB=Modal.DOB,
                    Address=Modal.Address,
                    CreatedDate=DateTime.Now,
                    Status=Modal.IsActive
                });
                if (msg != null)
                {
                    TempData["msg"] = msg;
                }
            }

            return View();
        }
    }
}