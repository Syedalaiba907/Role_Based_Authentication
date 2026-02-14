using System.ComponentModel.DataAnnotations.Schema;

namespace Role_Based_Authentication.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Products Products { get; set; }

        public string UserId { get; set; }

        public int Quantity { get; set; }
    }
}
