using InventoryManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.ViewModels
{
    public class CategoryViewModel
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 5)]
        public string Description { get; set; }

        public Category? Category { get; set; }

        public List<Product>? Products { get; set; }
    }
}