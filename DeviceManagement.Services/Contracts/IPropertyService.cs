using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.Services.Contracts
{
    public interface IPropertyService
    {
        List<PropertyItem> GetByCategory(int categoryId);
    }
}
