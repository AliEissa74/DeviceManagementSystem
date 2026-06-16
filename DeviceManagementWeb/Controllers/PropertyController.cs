using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DeviceManagement.Services.Contracts;

namespace DeviceManagementWeb.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IPropertyService service;

        public PropertyController(IPropertyService service)
        {
            this.service = service;
        }
        // GET: Property
        public ActionResult Index(int? id)
        {
            int targetCategoryId = id ?? 1;

            var properties = service.GetByCategory(targetCategoryId);

            return View(properties);
        }

        [HttpGet]
        public JsonResult GetProperties(int categoryId)
        {
            
            var properties = service.GetByCategory(categoryId);

            return Json(properties, JsonRequestBehavior.AllowGet);
        }

    }
}