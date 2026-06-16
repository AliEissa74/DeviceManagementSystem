using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.Services.Contracts
{
    public interface IDeviceService
    {
        List<Device> GetAll();

        Device GetById(int id);

        void Create(Device device);
        void Update(Device device);
        void Delete(int id);

        void AddPropertyValue(DevicePropertyValue value);

        List<DevicePropertyValue> GetPropertyValuesByDeviceId(int deviceId);


        void DeletePropertyValues(int deviceId);
    }
}
