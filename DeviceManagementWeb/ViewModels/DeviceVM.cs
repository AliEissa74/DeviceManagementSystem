using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DeviceManagementWeb.ViewModels
{
    /// view model for Create and edit also
    public class DeviceVM
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Device Name")]
        public string DeviceName { get; set; }



        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "Serial Number")]
        public string SerialNumber { get; set; }


        [Display(Name = "Acquisition Date")]
        public DateTime AcquisitionDate { get; set; }



        public string Memo { get; set; }

        public List<DevicePropertyVM> Properties { get; set; }


        public DeviceVM()
        {
            Properties = new List<DevicePropertyVM>();
        }

    }
}