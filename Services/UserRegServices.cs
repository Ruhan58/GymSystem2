using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using GymSystem2.Entity.Modals;
using GymSystem2.Entity;
using System.Data.Entity;

namespace GymSystem2.Services
{

    public interface IUserRegServices
    {
        Task<string> AddUser(UserTbl Modal);
        Task<string> UpdateUser(int UserId,UserTbl Modal);
        Task<string> DeleteUser(int UserId);
        Task<UserTbl> GetUserData(int UserId);
        Task<List<UserTbl>> GetUserList();

        Task<UserTbl> CheckLogIn(UserTbl Modal);

    }

    public class UserRegServices : IUserRegServices, IDisposable
    {

        private readonly EntityDbContext _db;
        public UserRegServices()
        {
            _db = new EntityDbContext();
        }

        public async Task<string> AddUser(UserTbl Modal)
        {
            try
            {
                if (Modal == null)
                {
                    return "Modal Are Null";
                }
                var Exists = await _db.UserTbls.Where(e=>e.Email== Modal.Email && e.Phone == Modal.Phone && e.Password==Modal.Password).FirstOrDefaultAsync();
                if (Exists != null) 
                {
                    return "This User Data Are Already Exists";
                }
                _db.UserTbls.Add(Modal);
                int row = await _db.SaveChangesAsync();
                if (row > 0)
                {
                    return "User Data Are Successfully Added";
                }
                else
                {
                    return "Something Wrong";
                }

            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public async Task<UserTbl> CheckLogIn(UserTbl Modal)
        {
            var user = await _db.UserTbls.FirstOrDefaultAsync(m => m.Email == Modal.Email && m.Password == Modal.Password);

            return user;  
        }



        public Task<string> DeleteUser(int UserId)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public Task<UserTbl> GetUserData(int UserId)
        {
            throw new NotImplementedException();
        }

        public Task<List<UserTbl>> GetUserList()
        {
            throw new NotImplementedException();
        }

        public Task<string> UpdateUser(int UserId, UserTbl Modal)
        {
            throw new NotImplementedException();
        }
    }
}