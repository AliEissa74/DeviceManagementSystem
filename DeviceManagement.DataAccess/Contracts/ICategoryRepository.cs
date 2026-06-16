using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.DataAccess.Contracts
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();

        Category GetById(int id);

        void Add(Category category);
    }
}
