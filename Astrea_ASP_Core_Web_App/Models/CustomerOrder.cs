using System;

namespace Astrea_ASP_Core_Web_App.Models
{
    public class CustomerOrder
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}
