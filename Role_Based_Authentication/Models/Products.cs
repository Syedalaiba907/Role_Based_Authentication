using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Role_Based_Authentication.Models
{
    public class Products
    {
        public int Id { get; set; }

        [Display (Name = "Product Name")]
        [Required]
        public string ProductName { get; set; }

        [Required]
        public double Price { get; set; }   

        [Required]
        public string Description { get; set; }

        [Required]
        public string Image {  get; set; }

        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
    }
}
