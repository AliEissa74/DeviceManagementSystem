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
    public class DevicePropertyValueRepository : IDevicePropertyValueRepository
    {
        private readonly ApplicationDbContext _db;
        public DevicePropertyValueRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public void Add(DevicePropertyValue value)
        {
            _db.DevicePropertyValues.Add(value);
            _db.SaveChanges();
        }

        public List<DevicePropertyValue> GetByDeviceId(int deviceId)
        {
            return _db.DevicePropertyValues
                           .Include(pv => pv.PropertyItem)
                           .Where(pv => pv.DeviceId == deviceId)
                           .ToList();
        }

        public void DeleteByDeviceId(int deviceId)
        {
            var values = _db.DevicePropertyValues
                .Where(x => x.DeviceId == deviceId)
                .ToList();


            _db.DevicePropertyValues.RemoveRange(values);

            _db.SaveChanges();
        }
    }
}
