using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Contracts;
using DeviceManagement.DataAccess.Models;
using DeviceManagement.Services.Contracts;

namespace DeviceManagement.Services.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository repository;
        public PropertyService(IPropertyRepository repository)
        {
            this.repository = repository;
        }

        public List<PropertyItem> GetByCategory(int categoryId)
        {
            return repository.GetByCategory(categoryId);
        }
    }
}
