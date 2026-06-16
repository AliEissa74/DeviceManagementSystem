using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.DataAccess.Contracts
{
    public interface IDevicePropertyValueRepository
    {
        void Add(DevicePropertyValue value);

        List<DevicePropertyValue> GetByDeviceId(int deviceId);

        void DeleteByDeviceId(int deviceId);
    }
}
