using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Order_Menu.Models
{
    public class TableMenu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        [Required]
        public string TableNumber { get; set; } // Số bàn
        public string? QRCode { get; set; } // Mã QR bàn
        public string Status { get; set; } // Trạng thái (Available, Occupied)
        public ICollection<Order> Orders { get; set; }
    }
}
