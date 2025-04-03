using System.ComponentModel.DataAnnotations;

namespace Order_Menu.Models
{
    public class Dish
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public required string Name { get; set; }

        [Range(0.01, 10000000)]
        public decimal Price { get; set; }

        public required string Description { get; set; }

        public string? ImageUrl { get; set; }

        public List<DishImage>? Images { get; set; }

        public int CategoryId { get; set; }

        public string? Slug { get; set; }

        public Category? Category { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsBestSeller { get; set; }
    }
}
