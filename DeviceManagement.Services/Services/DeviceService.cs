using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Contracts;
using DeviceManagement.DataAccess.Models;
using DeviceManagement.DataAccess.Repositories;
using DeviceManagement.Services.Contracts;

namespace DeviceManagement.Services.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly IDeviceRepository repository;
        private readonly IDevicePropertyValueRepository propertyRepository;
        // in
        private readonly IDevicePropertyValueRepository propertyValueRepository;

        public DeviceService(IDeviceRepository repository,IDevicePropertyValueRepository propertyRepository, IDevicePropertyValueRepository propertyValueRepository)
        {
            this.repository = repository;
            this.propertyRepository = propertyRepository;
            this.propertyValueRepository = propertyValueRepository;
        }
        public List<Device> GetAll()
        {
            return repository.GetAll();
        }

        public Device GetById(int id)
        {
            return repository.GetById(id);
        }

        public void Create(Device device)
        {
            repository.Add(device);
        }

        public void AddPropertyValue(DevicePropertyValue value)
        {
            propertyRepository.Add(value);
        }

        public List<DevicePropertyValue> GetPropertyValuesByDeviceId(int deviceId)
        {
            
            return propertyRepository.GetByDeviceId(deviceId);
        }


        public void Update(Device device)
        {
            repository.Update(device);
        }
        public void Delete(int id)
        {
            repository.Delete(id);
        }

        public void DeletePropertyValues(int deviceId)
        {
            propertyValueRepository.DeleteByDeviceId(deviceId);
        }

    }
}
