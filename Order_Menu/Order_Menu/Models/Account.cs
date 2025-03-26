using System.ComponentModel.DataAnnotations;

namespace Order_Menu.Models
{
    public class Account
    {
        public required string Id { get; set; } // Id từ IdentityUser

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; } // Vai trò của tài khoản

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không trùng khớp.")]
        public string ConfirmPassword { get; set; }
        [Required]
        public string Role { get; set; } // Vai trò của tài khoản
    }
}
