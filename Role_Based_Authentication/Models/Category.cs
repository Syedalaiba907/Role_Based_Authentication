using System.ComponentModel.DataAnnotations;

namespace Role_Based_Authentication.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Display(Name = "Category Name")]
        [Required]
        public string CategoryName { get; set; }
    }
}
