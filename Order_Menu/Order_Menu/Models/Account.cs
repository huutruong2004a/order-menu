using System.ComponentModel.DataAnnotations;

namespace Order_Menu.Models
{
    public class Account
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        [RegularExpression(@"^(?=.*[A-Z])(?=.*[!@#$%^&*()_+\-=\[\]{}\\|:;""'<>,.?/~` ]).{6,}$",
            ErrorMessage = "Mật khẩu phải chứa ít nhất một ký tự in hoa và một ký tự đặc biệt (!@#$%^&*).")]
        public string Password { get; set; } = string.Empty;

        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
