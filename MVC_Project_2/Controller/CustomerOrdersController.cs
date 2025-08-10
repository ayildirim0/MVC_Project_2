using Microsoft.AspNetCore.Mvc;
using MVC_Project_2.Models;

namespace MVC_Project_2.Controllers
{
    public class CustomerOrdersController : Controller
    {
        public IActionResult Index()
        {
            var customr = new CustomerModel()
            {
                CustomerId = 1,
                FirstName ="Ali",
                LastName = "Yıldız",
                Email = "ali145@gmail.com"
            };
            var orders = new List<OrderModel>
            {
                new OrderModel { OrderId = 101, ProductName = "Laptop", Price = 15000m, Quantity = 1 },
                new OrderModel { OrderId = 102, ProductName = "Telefon", Price = 9000m, Quantity = 2 },
                new OrderModel { OrderId = 103, ProductName = "Kulaklık", Price = 500m, Quantity = 3 }
            };
            var customerorder = new CustomerOrderViewModel()
            {
                customerModel = customr,
                Orders = orders
            };

            return View(customerorder);
        }
    }
}
