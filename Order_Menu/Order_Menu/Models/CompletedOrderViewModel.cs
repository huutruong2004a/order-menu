namespace Order_Menu.Models
{
    public class CompletedOrderViewModel
    {
        public Order? Order { get; set; }
        public List<OrderHistory> OrderHistories { get; set; } = new List<OrderHistory>();
    }
}