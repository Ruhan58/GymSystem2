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
    public class ClientSubscriptionPageController : Controller
    {
        // GET: ClientSubscriptionPage
       

        private readonly ISubscriptionServices _db;
        public ClientSubscriptionPageController()
        {
            _db = new SubscriptionServices();
        }
        public async Task<ActionResult> SubscriptionForm(int id=0)
        {
            if (Session["UserId"] != null)
            {
                var data = await _db.GetPlanData(id);
                var udata = await _db.GetUserData(Convert.ToInt32(Session["UserId"].ToString()));


                if (data != null && udata != null)
                {
                    return View(new SubscriptionTableDTO()
                    {
                        UserId=udata.UserId,
                        UserName=udata.FullName,
                        MembershipPlanId=data.PlanId,
                        DurationMonth=data.DurationInMonths,
                        MembershipPlanName=data.PlanName,
                        Amount=data.Price,
                        StartDate=null,
                        EndDate=null
                    });
                }
                return View();
            }
            else
            {
                return RedirectToAction("LoginForm", "ClientLogIn");
            }
           

        }
        [HttpPost]
        public async Task<ActionResult> SubscriptionForm(SubscriptionTableDTO Modal, int id = 0)
        {


            if(Modal!=null)
            {
                string msg = await _db.AddSubsciption(new SubscriptionTbl()
                {
                    UserId=Modal.UserId,
                    Amount=Modal.Amount,
                    MembershipPlanId=id,
                    StartDate=(DateTime)Modal.StartDate,
                    
                    EndDate=(DateTime)Modal.EndDate,
                    PaymentMethod=Modal.PaymentMethod,

                });
                if(msg!=null)
                {
                    TempData["msg"] = msg;
                }
            }


            return View(Modal);
        }
    }
}