namespace Order_Menu.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; } // Navigation property
        public int ? DishId { get; set; }
        public Dish? Dish { get; set; }
        public int Quantity { get; set; } // Số lượng
        public decimal UnitPrice { get; set; } // Giá tại thời điểm đặt
        public string? Note { get; set; } // Ghi chú món ăn
    }
}
