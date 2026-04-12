using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Http;

namespace CustomUserManagement.Models

{

    public class Product

    {

        public int Id { get; set; }
 
        [Required]

        public string Name { get; set; } = string.Empty;
 
        public string? Description { get; set; }
 
        [DataType(DataType.Currency)]

        public decimal Price { get; set; }
 
        public int Stock { get; set; }
 
        public string? ImageUrl { get; set; }
 
        [NotMapped]

        public IFormFile? ImageFile { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }
 
        public bool IsActive { get; set; } = true;
 
        [NotMapped]

        public bool IsFavorite { get; set; }

    }

}
