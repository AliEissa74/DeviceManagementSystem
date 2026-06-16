using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceManagement.DataAccess.Models
{
    public class Device
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Device name is required")]
        [Display(Name = "Device Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "serial No is required")]
        [Index(IsUnique = true)]
        [StringLength(100)]
        [Display(Name = "Serial Number")]
        public string SerialNumber { get; set; }
        [Required]
        [Display(Name = "Acquisition Date")]
        public DateTime AcquisitionDate { get; set; }
        public string Memo { get; set; }     // Optional memo field for additional info

        [Required]
        [Display(Name = "Category Id")]
        public int CategoryId { get; set; }
        // Navigation property
        public Category Category { get; set; }
    }
}
