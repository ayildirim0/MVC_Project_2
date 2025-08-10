namespace MVC_Project_2.Models
{
    public class OrderModel
    {
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
    }
}
