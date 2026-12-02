using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.ViewModels
{
    public class AIViewModel
    {
        [Required]
        public string Question { get; set; }

        public string? Answer { get; set; }
    }
}