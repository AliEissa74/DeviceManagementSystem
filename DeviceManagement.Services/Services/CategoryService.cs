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
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository repository;

        public CategoryService(ICategoryRepository repository)
        {
            this.repository = repository;
        }

        public List<Category> GetAll()
        {
            return repository.GetAll();
        }

        public void Create(Category category)
        {
            repository.Add(category);
        }
    }
}
