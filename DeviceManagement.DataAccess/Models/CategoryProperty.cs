using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceManagement.DataAccess.Models
{
    public class CategoryProperty
    {
        // no need for Id as this is a join table
        //primary key will be composite of CategoryId and PropertyItemId
        public int CategoryId { get; set; }
        public int PropertyItemId { get; set; }

        // Navigation properties
        public Category Category { get; set; }
        public PropertyItem PropertyItem { get; set; }
    }
}
