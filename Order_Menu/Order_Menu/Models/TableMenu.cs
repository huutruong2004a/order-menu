using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Order_Menu.Models
{
    public class TableMenu
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string TableNumber { get; set; } = string.Empty;  // Số bàn
        public string? QRCode { get; set; } // Mã QR bàn
        public string Status { get; set; } = string.Empty; // Trạng thái (Available, Occupied)
        public string? Slug { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
