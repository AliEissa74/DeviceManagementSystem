using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.DataAccess.Contracts
{
    public interface IPropertyRepository
    {
        List<PropertyItem> GetByCategory(int categoryId);

    }
}
