using System.ComponentModel.DataAnnotations;

namespace Order_Menu.Models
{
    public class Table
    {
        public int Id { get; set; }
        [Required]
        public string TableNumber { get; set; } // Số bàn
        public string? QRCode { get; set; } // Mã QR bàn
        public string Status { get; set; } // Trạng thái (Available, Occupied)
        public ICollection<Order> Orders { get; set; }
    }
}
