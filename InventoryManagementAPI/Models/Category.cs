using System.ComponentModel.DataAnnotations;

namespace InventoryManagementAPI.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        public List<Product>? Products { get; set; }
    }
}

