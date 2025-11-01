using System.ComponentModel.DataAnnotations;

namespace BlazorVeljkoDjokic.Data
{
    public class OrderDetail
    {
        public int Id { get; set; }
        public int OrderHeaderID { get; set; }

        public OrderHeader OrderHeader { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
        [Required]
        public int Count { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public string ProductName { get; set; } 

    }
}
