using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Contracts;
using DeviceManagement.DataAccess.Data;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.DataAccess.Repositories
{
    public class DeviceRepository : IDeviceRepository
    {
        private readonly ApplicationDbContext _db;

        public DeviceRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Device> GetAll()
        {
            return _db.Devices.Include(d => d.Category).ToList();
        }
        public Device GetById(int id)
        {
            return _db.Devices.Find(id);
        }
        public void Add(Device device)
        {
            _db.Devices.Add(device);
            _db.SaveChanges();
        }
        public void Update(Device device)
        {
            _db.Entry(device).State = EntityState.Modified;
            _db.SaveChanges();
        }
        public void Delete(int id)
        {
            Device device = GetById(id);
            if (device != null)
            {
                _db.Devices.Remove(device);
                _db.SaveChanges();
            }
        }
    }
}
