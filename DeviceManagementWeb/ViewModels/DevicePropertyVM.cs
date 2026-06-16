using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DeviceManagementWeb.ViewModels
{
    public class DevicePropertyVM
    {
        public int PropertyItemId { get; set; }


        [Display(Name = "Property")]
        public string PropertyName { get; set; }

        [Required(ErrorMessage = "This specification field is required.")]
        [Display(Name = "Value")]
        public string Value { get; set; }
    }
}