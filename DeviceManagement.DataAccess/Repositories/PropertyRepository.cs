using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Contracts;
using DeviceManagement.DataAccess.Data;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.DataAccess.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly ApplicationDbContext _db;
        public PropertyRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public List<PropertyItem> GetAll()
        {
            return _db.PropertyItems.ToList();
        }
        public List<PropertyItem> GetByCategory(int categoryId)
        {
            return _db.CategoryProperties.Where(p => p.CategoryId == categoryId).Select(p => p.PropertyItem).ToList();
        }
    }
}
