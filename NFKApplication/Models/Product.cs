using System.ComponentModel.DataAnnotations;

namespace NFKApplication.Models
{

    public class Product
    {
        [Key]
        public string Sku { get; set; }
        public string Name { get; set; }

        public decimal Price { get; set; }

        //Path seems like a bad idea
        public string ImagePath { get; set; }
    }
}
