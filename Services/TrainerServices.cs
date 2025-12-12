using GymSystem2.Entity;
using GymSystem2.Entity.Modals;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace GymSystem2.Services
{
    public interface ITrainerServices
    {
        Task<string> AddTrainer(TrainerTbl model);
        Task<string> UpdateTrainer(int TrainerId, TrainerTbl model);
        Task<string> DeleteTrainer(int TrainerId);
        Task<TrainerTbl> GetTrainerData(int TrainerId);
        Task<List<TrainerTbl>> GetTrainerList();
    }


    public class TrainerServices : ITrainerServices, IDisposable
    {
        private readonly EntityDbContext _db;
        public TrainerServices()
        {
            _db = new EntityDbContext();
        }
        public async Task<string> AddTrainer(TrainerTbl model)
        {
            try
            {
                if (model == null)
                {
                    return "Modal Are Null";
                }
                var Exists = await _db.TrainerTbls.Where(m => m.Email == model.Email && m.Phone == model.Phone).FirstOrDefaultAsync();
                if (Exists != null)
                {
                    return "This Data Are Already Exists";
                }
                _db.TrainerTbls.Add(model);
                int row = await _db.SaveChangesAsync();
                if (row > 0)
                {
                    return "Trainer Data Are Added Successfully";
                }
                else
                {
                    return "Failed to Add Trainer";
                }
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public async Task<string> DeleteTrainer(int TrainerId)
        {
            try
            {
                if (TrainerId == null)
                {
                    return "Id Are Null";
                }
                var data =  _db.TrainerTbls.Find(TrainerId);
                _db.TrainerTbls.Remove(data);
                int row = await _db.SaveChangesAsync();
                if (row > 0)
                {
                    return "Trainer Data Are Deleted Successfully";
                }
                else
                {
                    return "Failed to Add Trainer";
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

        public Task<TrainerTbl> GetTrainerData(int TrainerId)
        {
           return _db.TrainerTbls. FindAsync(TrainerId);
        }

        public async Task<List<TrainerTbl>> GetTrainerList()
        {
            return await _db.TrainerTbls.ToListAsync();
        }

        public async Task<string> UpdateTrainer(int TrainerId, TrainerTbl model)
        {
            try
            {
                if (model == null)
                {
                    return "Modal Are Null";
                }
                if(TrainerId==null)
                {
                    return "TrainerId Are Null";
                }
              
                var data = await _db.TrainerTbls.FindAsync(TrainerId);
                if(data==null)
                {
                    return "Trainer Data Not Found";
                }
                data.TrainerName = model.TrainerName;
                data.Phone = model.Phone;
                data.Email = model.Email;
                data.Experience = model.Experience;
                data.Salary = model.Salary;
                data.Image = model.Image;
                data.Status = model.Status;
                data.JoiningDate = model.JoiningDate;

                int row = await _db.SaveChangesAsync();
                if (row > 0)
                {
                    return "Trainer Data Are Updated Successfully";
                }
                else
                {
                    return "Failed to Add Trainer";
                }

            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

       
    }
}