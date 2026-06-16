using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DeviceManagement.Services.Contracts;

namespace DeviceManagementWeb.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService service;
        public CategoryController(ICategoryService service)
        {
            this.service = service;
        }
        // GET: Category
        public ActionResult Index()
        {
            var categories = service.GetAll();

            return View(categories);
        }
    }
}