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
    public class MemberShipController : Controller
    {

        private readonly IMemberShipSrvices _db;

        public List<MembershipPlanTbl> MemberList { get; set; }
        public MemberShipController()
        {
            _db = new MemberShipSrvices();
        }

        // GET: MemberShip
        public async Task<ActionResult> MemberShipForm(int id =0)
        {
            if(id>0)
            {
                var data = await _db.GetMembershipplanData(id);
                if(data != null)
                {
                    return View(new MemberShipFormDTO()
                    {
                        PlanName=data.PlanName,
                        DurationInMonths=data.DurationInMonths,
                        Status=data.Status,
                        Price=data.Price,
                        Description=data.Description
                    });
                }
            }
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> MemberShipForm(MemberShipFormDTO Modal, int id = 0)
        {

            if(Modal!=null)
            {

                if (id > 0)
                {
                    string msg = await _db.UpdateMembershipplan(id,new Entity.Modals.MembershipPlanTbl
                    {
                        Description = Modal.Description,
                        DurationInMonths = Modal.DurationInMonths,
                        PlanName = Modal.PlanName,
                        Price = Modal.Price,
                        Status = Modal.Status
                    });
                    if (msg != null)
                    {
                        ViewBag.Message = msg;
                        
                    }
                    else
                    {
                        ViewBag.Message = msg;
                    }
                }
                else
                {


                    string msg = await _db.AddMembershipplan(new Entity.Modals.MembershipPlanTbl
                    {
                        Description = Modal.Description,
                        DurationInMonths = Modal.DurationInMonths,
                        PlanName = Modal.PlanName,
                        Price = Modal.Price,
                        Status = Modal.Status
                    });
                    if (msg != null)
                    {
                        ViewBag.Message = msg;
                    }
                    else
                    {
                        ViewBag.Message = msg;
                    }
                }
            }


            return View();
        }

        public async Task<ActionResult> MemberShipList()
        {
            ViewData["MemberList"]=await _db.GetMembershipplanList();

            return View();
        }


        public async Task<ActionResult> Delete(int id)
        {
            if(id>0)
            {
                string msg = await _db.DeleteMembershipplan(id);
                TempData["Message"] = msg;
            }
            return RedirectToAction("MemberShipList");
        }
    }
}