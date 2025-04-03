using System.ComponentModel.DataAnnotations;

namespace Order_Menu.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public required string Name { get; set; }
        public string? Slug { get; set; }

        public List<Dish>? Dishes { get; set; }
    }
}
