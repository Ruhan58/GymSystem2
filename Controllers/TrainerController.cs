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
    public class TrainerController : Controller
    {


        private readonly ITrainerServices _db;
        public TrainerController()
        {
            _db = new TrainerServices();
        }

        // GET: Trainer
        public ActionResult TrainerForm(int Id=0)
        {
            if(Id>0)
            {
                var data =  _db.GetTrainerData(Id).Result;
                if(data!=null)
                {
                    TrainerTblDTO Modal = new TrainerTblDTO
                    {
                        TrainerId = data.TrainerId,
                        TrainerName = data.TrainerName,
                        Phone = data.Phone,
                        Email = data.Email,
                        Salary = data.Salary,
                        JoiningDate = data.JoiningDate,
                        Status = data.Status,
                        Experience = data.Experience,
                        Image = data.Image
                    };
                    return View(Modal);
                }
            }


            return View();
        }
        [HttpPost]
        public async Task<ActionResult> TrainerForm(TrainerTblDTO Modal,int Id=0)
        {

            if(Modal!=null)
            {

                if(Modal.ImageUpload!=null)
                {
                    Modal.ImageUpload.SaveAs(Server.MapPath("~/Image/" + Modal.ImageUpload.FileName));
                    Modal.Image = "~/Image/" + Modal.ImageUpload.FileName;
                }



                if (Id > 0)
                {
                    string msg = await _db.UpdateTrainer(Id,new Entity.Modals.TrainerTbl
                    {
                        TrainerName = Modal.TrainerName,
                        Phone = Modal.Phone,
                        Email = Modal.Email,
                        Salary = Modal.Salary,
                        Image=Modal.Image,
                        JoiningDate = Modal.JoiningDate,
                        Status = Modal.Status,
                        Experience = Modal.Experience
                    });

                    if (msg != null)
                    {
                        ViewBag.Message = msg;
                    }
                }
                else
                {
                    string msg = await _db.AddTrainer(new Entity.Modals.TrainerTbl
                    {
                        TrainerName = Modal.TrainerName,
                        Phone = Modal.Phone,
                        Email = Modal.Email,
                        Salary = Modal.Salary,
                        JoiningDate = Modal.JoiningDate,
                        Status = Modal.Status,
                        Image = Modal.Image, 
                        Experience = Modal.Experience
                    });

                    if (msg != null)
                    {
                        ViewBag.Message = msg;
                    }
                }
            }
            return View();
        }

        public async Task<ActionResult> TrainerList()
        {
            ViewData["Data"] = await _db.GetTrainerList();
            return View();
        }

        public async Task<ActionResult> Delete(int id = 0)
        {
            string msg = await _db.DeleteTrainer(id);
            if(msg!=null)
            {
                TempData["msg"] = msg;
            }
            return RedirectToAction("TrainerList");
        }
    }
}