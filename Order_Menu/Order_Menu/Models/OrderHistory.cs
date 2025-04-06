namespace Order_Menu.Models
{
    public class OrderHistory
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string DishName { get; set; } = string.Empty; // Tên món ăn
        public int Quantity { get; set; } // Số lượng
        public decimal UnitPrice { get; set; } // Giá tại thời điểm đặt
        public DateTime OrderDate { get; set; } // Ngày đặt hàng
        public decimal TotalAmount { get; set; } // Tổng tiền của món ăn (Quantity * UnitPrice)
    }
}
