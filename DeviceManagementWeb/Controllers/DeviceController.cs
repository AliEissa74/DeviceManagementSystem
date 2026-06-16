using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DeviceManagement.DataAccess.Models;
using DeviceManagement.Services.Contracts;
using DeviceManagementWeb.ViewModels;

namespace DeviceManagementWeb.Controllers
{
    public class DeviceController : Controller
    {
        private readonly IDeviceService deviceService;
        private readonly ICategoryService categoryService;
        private readonly IPropertyService propertyService;

        public DeviceController(IDeviceService deviceService, ICategoryService categoryService, IPropertyService propertyService)
        {
            this.deviceService = deviceService;
            this.categoryService = categoryService;
            this.propertyService = propertyService;
        }
        // GET: Device
        public ActionResult Index()
        {
            var devices = deviceService.GetAll();
            return View(devices);
        }

        public ActionResult Create()
        {
            ViewBag.Categories = categoryService.GetAll();
            // Initialize the AcquisitionDate to the current date when creating a new device
            return View(new DeviceVM
            {
                AcquisitionDate = DateTime.Now,
            });
        }

        [HttpPost]
        public ActionResult Create(DeviceVM model)
        {
            // handle error if category is not selected
            if (model.CategoryId == 0)
            {
                ModelState.AddModelError("CategoryId", "Please select a valid category.");
            }

            // Check if the SerialNumber already exists in the database
            var isSerialExists = deviceService.GetAll().Any(d => d.SerialNumber == model.SerialNumber);

            if (isSerialExists)
            {
                ModelState.AddModelError("SerialNumber", "This Serial Number is already in use.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = categoryService.GetAll();
                return View(model);
            }


            // Create a new Device object and populate it with data from the model
            var device = new Device
            {
                Name = model.DeviceName,
                CategoryId = model.CategoryId,
                AcquisitionDate = model.AcquisitionDate,
                SerialNumber = model.SerialNumber,
                Memo = model.Memo
            };

            deviceService.Create(device);

            foreach (var item in model.Properties)
            {
                if (string.IsNullOrWhiteSpace(item.Value))
                {
                    continue; // Skip empty values
                }

                deviceService.AddPropertyValue(
                    new DevicePropertyValue
                    {
                        DeviceId = device.Id,

                        PropertyItemId =
                        item.PropertyItemId,

                        Value = item.Value
                    });
            }

            return RedirectToAction("Index");
        }

        public JsonResult GetProperties(int categoryId)
        {
            var result =
                propertyService.GetByCategory(categoryId);


            return Json(
                result,
                JsonRequestBehavior.AllowGet
            );
        }
        
        //---- Edit ----

        //Get: Edit
        public ActionResult Edit(int id)
        {

            var device = deviceService.GetById(id);
            if (device == null)
            {
                return HttpNotFound();
            }
            var propertyValues = deviceService.GetPropertyValuesByDeviceId(id);

            var model = new DeviceVM
            {
                Id = device.Id,
                DeviceName = device.Name,
                CategoryId = device.CategoryId,
                SerialNumber = device.SerialNumber,
                AcquisitionDate = device.AcquisitionDate,
                Memo = device.Memo,
                Properties = propertyValues != null ? propertyValues.Select(pv => new DevicePropertyVM
                {
                    PropertyItemId = pv.PropertyItemId,
                    Value = pv.Value,
                    PropertyName = pv.PropertyItem.PropertyDescription
                }).ToList()
                : new List<DevicePropertyVM>()
            };
            ViewBag.Categories = categoryService.GetAll();
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(DeviceVM model)
        {
            // handle error if category is not selected
            if (model.CategoryId == 0)
            {
                ModelState.AddModelError("CategoryId", "Please select a valid category.");
            }
            // Check if the SerialNumber already exists in the database for another device
            var isSerialExists = deviceService.GetAll().Any(d => d.SerialNumber == model.SerialNumber && d.Id != model.Id);

            if (isSerialExists)
            {
                ModelState.AddModelError("SerialNumber", "This Serial Number is already in use by another device.");
            }

            if (!ModelState.IsValid)
            {
                var deviceData = deviceService.GetById(model.Id);
                if (model.Properties != null && deviceData != null)
                {
                    
                    var propertyValues = deviceService.GetPropertyValuesByDeviceId(model.Id);
                    foreach (var prop in model.Properties)
                    {
                        var original = propertyValues?.FirstOrDefault(p => p.PropertyItemId == prop.PropertyItemId);
                        if (original != null)
                        {
                            prop.PropertyName = original.PropertyItem.PropertyDescription;
                        }
                    }
                }

                ViewBag.Categories = categoryService.GetAll();
                return View(model);
            }

            // 1. Get existing device from database
            var device = deviceService.GetById(model.Id);
            if (device == null)
            {
                return HttpNotFound();
            }

            // 2. Update parent values
            device.Name = model.DeviceName;
            device.CategoryId = model.CategoryId;
            device.SerialNumber = model.SerialNumber;
            device.AcquisitionDate = model.AcquisitionDate;
            device.Memo = model.Memo;

            deviceService.Update(device);

            // remove old values
            deviceService.DeletePropertyValues(device.Id);

            if (model.Properties != null)
            {
                foreach (var item in model.Properties)
                {
                    if (string.IsNullOrWhiteSpace(item.Value))
                    {
                        continue;
                    }

                    deviceService.AddPropertyValue(new DevicePropertyValue
                    {
                        DeviceId = device.Id,
                        PropertyItemId = item.PropertyItemId,
                        Value = item.Value
                    });
                }
            }
            return RedirectToAction("Index");
        }

        // ---- Delete ----
        public ActionResult Delete(int id)
        {
            deviceService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}   