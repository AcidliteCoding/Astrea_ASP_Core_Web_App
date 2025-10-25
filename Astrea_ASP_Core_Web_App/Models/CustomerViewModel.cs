using System.Collections.Generic;
using System.Linq;

namespace Astrea_ASP_Core_Web_App.Models
{
    public class CustomerViewModel
    {
        public int CustomerNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;   // String.Empty avoids null.
        public string LastName { get; set; } = string.Empty;    // String.Empty avoids null.

        // get-only property: "FirstName LastName"
        public string FullName => $"{FirstName} {LastName}";

        // List of customer's orders. And new() works similar to String.Empty to avoid being null.
        public List<CustomerOrder> Orders { get; set; } = new();    

        // Property that uses LINQ, and iterates through Orders and sums each o.Total in a single return decimal value.
        public decimal OrdersTotal => Orders.Sum(o => o.Total);
    }
}
