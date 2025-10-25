using Microsoft.AspNetCore.Mvc;
using Astrea_ASP_Core_Web_App.Models;
using System;

namespace Astrea_ASP_Core_Web_App.Controllers
{
    //Defined a Controller which inherits from Controller (helps with functions like View(), Redirection, etc.).
    public class CustomerController : Controller
    {
        // GET: /Customer/Orders
        public IActionResult Orders()
        {   
            // Setting basic customer data, simulating a database.
            var vm = new CustomerViewModel
            {
                CustomerNumber = 12345,
                FirstName = "John",
                LastName = "Smith"
            };

            vm.Orders.AddRange(new[]
            {
                new CustomerOrder
                {
                    OrderId = 1001,
                    OrderDate = new DateTime(2024, 11, 1),
                    Description = "Wireless Mouse",
                    Total = 24.99m
                },
                new CustomerOrder
                {
                    OrderId = 1002,
                    OrderDate = new DateTime(2024, 12, 15),
                    Description = "Mechanical Keyboard",
                    Total = 89.50m
                },
                new CustomerOrder
                {
                    OrderId = 1003,
                    OrderDate = new DateTime(2025, 1, 10),
                    Description = "27\" 4K Monitor",
                    Total = 349.00m
                }
            });

            return View(vm);
        }
    }
}
