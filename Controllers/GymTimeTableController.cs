using GymSystem2.Entity.Modals;
using GymSystem2.Models;
using GymSystem2.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Controllers
{
    public class GymTimeTableController : Controller
    {
        private readonly IGymTimeTableServices _db;
        public GymTimeTableController()
        {
            _db=new GymTimeTableServices(); 
        }
        public GymTimeTableDTO timedata { get; set; }

        // GET: GymTimeTable
        public async Task<ActionResult> TimeTableForm(int id = 0)
        {
            ViewData["Trainerlist"] = await _db.GetTrainerList();
            if (id>0)
            {
                
                var data = await _db.GetGymTimeById(id);
                if(data!=null)
                {
                    return View(new GymTimeTableDTO()
                    {
                        StartTime=data.StartTime,
                        EndTime=data.EndTime,
                        TrainerId=data.TrainerId,
                        DayName=data.DayName,
                        Status=data.Status,
                        Description = data.Description
                    });
                }
            }

            
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> TimeTableForm(GymTimeTableDTO Modal,int id=0)
        {
            if(Modal != null)
            {

                if (id > 0)
                {
                    string msg = await _db.UpdateGymTime(id,new Entity.Modals.GymTimeTableTbl
                    {
                        DayName = Modal.DayName,
                        StartTime = Modal.StartTime,
                        EndTime = Modal.EndTime,
                        TrainerId = Modal.TrainerId,
                        Description = Modal.Description,
                        Status = Modal.Status
                    });
                    if (!string.IsNullOrEmpty(msg))
                    {
                        ViewBag.Message = msg;
                    }
                }
                else
                {
                    string msg = await _db.AddGymTime(new Entity.Modals.GymTimeTableTbl
                    {
                        DayName = Modal.DayName,
                        StartTime = Modal.StartTime,
                        EndTime = Modal.EndTime,
                        TrainerId = Modal.TrainerId,
                        Description = Modal.Description,
                        Status = Modal.Status
                    });
                    if (!string.IsNullOrEmpty(msg))
                    {
                        ViewBag.Message = msg;
                    }
                }
            }
            return View();
        }


        public async Task<ActionResult> TimeTableList()
        {
            ViewData["trainerlist"] = await _db.GetAllGymTimeData();
            return View();
        }

        public async Task<ActionResult> Delete(int id=0)
        {
            if(id>0)
            {
                string msg = await _db.DeleteGymTime(id);
                TempData["msg"] = msg;
            }
            return RedirectToAction("TimeTableList");
        }
    }
}