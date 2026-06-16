using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.DataAccess.Contracts
{
    public interface IDeviceRepository
    {
        List<Device> GetAll();

        Device GetById(int id);

        void Add(Device device);

        void Update(Device device);

        void Delete(int id);
    }
}
