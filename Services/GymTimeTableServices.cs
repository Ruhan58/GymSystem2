using GymSystem2.Entity;
using GymSystem2.Entity.Modals;
using GymSystem2.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GymSystem2.Services
{

    public interface IGymTimeTableServices
    {
        Task<string> AddGymTime(GymTimeTableTbl Modal);
        Task<string> UpdateGymTime(int TimeTableId, GymTimeTableTbl Modal);
        Task<string> DeleteGymTime(int TimeTableId);
        Task<List<GymTimeTableDTO>> GetAllGymTimeData();
        Task<GymTimeTableTbl> GetGymTimeById(int TimeTableId);

        Task<List<SelectListItem>> GetTrainerList();
    }

    public class GymTimeTableServices : IGymTimeTableServices, IDisposable
    {

        private readonly EntityDbContext _db;
        public GymTimeTableServices()
        {
            _db = new EntityDbContext();
        }


        public async Task<string> AddGymTime(GymTimeTableTbl Modal)
        {
            try
            {
                if(Modal == null)
                {
                    return "Modal is null";
                }
                var Exists = await _db.GymTimeTableTbls.Where(x => x.DayName == Modal.DayName && x.StartTime == Modal.StartTime && x.EndTime == Modal.EndTime && x.TrainerId == Modal.TrainerId).FirstOrDefaultAsync();
                if(Exists != null)
                {
                    return "This time slot already exists.";
                }
                _db.GymTimeTableTbls.Add(Modal);
                int row = await _db.SaveChangesAsync();
                if(row > 0)
                {
                    return "Gym time added successfully.";
                }
                else
                {
                    return "Failed to add gym time.";
                }
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public async Task<string> DeleteGymTime(int TimeTableId)
        {
            try
            {
                if(TimeTableId==0)
                {
                    return "Id Are Null";
                }
                var data = await _db.GymTimeTableTbls.FindAsync(TimeTableId);
                if(data == null)
                {
                    return "Data Are Not Found";
                }
                _db.GymTimeTableTbls.Remove(data);
                int row = await _db.SaveChangesAsync();
                if(row>0)
                {
                    return "Data Are Delte Succesfully";
                }
                else
                {
                    return "Something Went Wrong";
                }
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<List<GymTimeTableDTO>> GetAllGymTimeData()
        {
            var data = await (from trainertbl in _db.TrainerTbls join timetbl
                       in _db.GymTimeTableTbls on trainertbl.TrainerId equals timetbl.TrainerId
                       select new GymTimeTableDTO
                       {
                           TimeTableId = timetbl.TimeTableId,
                           DayName = timetbl.DayName,
                           StartTime = timetbl.StartTime,
                           EndTime = timetbl.EndTime,
                           TrainerId = timetbl.TrainerId,
                           Tariner = trainertbl.TrainerName,
                           Description = timetbl.Description,
                           Status = timetbl.Status
                       }).ToListAsync();
            return data;
        }

        public async Task<GymTimeTableTbl> GetGymTimeById(int TimeTableId)
        {
            return await _db.GymTimeTableTbls.FindAsync(TimeTableId);
        }

        public async Task<List<SelectListItem>> GetTrainerList()
        {
            List<SelectListItem> TrainerData = new List<SelectListItem>();
            var data = await _db.TrainerTbls.ToListAsync();
            foreach (var item in data)
            {
                TrainerData.Add(new SelectListItem
                {
                    Text = item.TrainerName,
                    Value = item.TrainerId.ToString()
                });
            }
            return TrainerData;
        }

        public async Task<string> UpdateGymTime(int TimeTableId, GymTimeTableTbl Modal)
        {
            try
            {

                if (Modal == null)
                {
                    return "Modal is null";
                }
                if(TimeTableId == 0)
                {
                    return "Id Are Null";
                }
                var Exists = await _db.GymTimeTableTbls.Where(x => x.DayName == Modal.DayName && x.StartTime == Modal.StartTime && x.EndTime == Modal.EndTime && x.TrainerId == Modal.TrainerId).FirstOrDefaultAsync();
                if (Exists != null)
                {
                    return "This time slot already exists.";
                }
                var data = await _db.GymTimeTableTbls.FindAsync(TimeTableId);
                if(data == null)
                {
                    return "Data Are Not Found";
                }
                data.StartTime = Modal.StartTime;
                data.EndTime = Modal.EndTime;
                data.Status = Modal.Status;
                data.Description = Modal.Description;
                data.TrainerId = Modal.TrainerId;
                data.DayName = Modal.DayName;
                int row = await _db.SaveChangesAsync();
                if (row > 0)
                {
                    return "Gym time Updated successfully.";
                }
                else
                {
                    return "Failed to add gym time.";
                }
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }
    }
}