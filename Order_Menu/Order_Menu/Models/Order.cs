using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Order_Menu.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? CustomerPhone { get; set; } // SĐT khách hàng (nếu đăng ký tích điểm)
        public int TableId { get; set; } // Bàn
        public TableMenu? Table { get; set; }
        public DateTime OrderDate { get; set; } // Thời gian đặt
        public string Status { get; set; } = string.Empty; // Trạng thái (Pending, Confirmed, Completed, Cancelled)
        public decimal TotalAmount { get; set; } // Tổng tiền
        public string? Note { get; set; } // Ghi chú đơn hàng
        public bool IsPaid { get; set; } // Trạng thái thanh toán
        public string? Slug { get; set; }

        public string? Feedback { get; set; } // Phản hồi từ khách
        [ForeignKey("TableId")]
        [ValidateNever]
        /*public  ICollection<OrderDetail> ? OrderDetails { get; set; } // Chi tiết đơn hàng*/
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>(); // Không nullable, khởi tạo mặc định
    }
}
