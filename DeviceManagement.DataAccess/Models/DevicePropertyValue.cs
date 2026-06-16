using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceManagement.DataAccess.Models
{
    public class DevicePropertyValue
    {
        public int Id { get; set; }
        public int DeviceId { get; set; }
        public int PropertyItemId { get; set; }
        [Required]
        public string Value { get; set; }
        // Navigation properties
        public Device Device { get; set; }
        public PropertyItem PropertyItem { get; set; }
    }
}
