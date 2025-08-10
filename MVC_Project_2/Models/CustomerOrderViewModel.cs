namespace MVC_Project_2.Models
{
    public class CustomerOrderViewModel
    {
        public CustomerModel customerModel { get; set; }
        public List<OrderModel> Orders { get; set; }
    }
}
