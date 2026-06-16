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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public List<Category> GetAll()
        {
            return _db.Categories.ToList();
        }
        public Category GetById(int id)
        {
            return _db.Categories.Find(id);
        }

        public void Add(Category category)
        {
            _db.Categories.Add(category);
            _db.SaveChanges();
        }


    }
}
