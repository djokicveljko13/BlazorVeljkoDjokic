using System.ComponentModel.DataAnnotations;

namespace BlazorVeljkoDjokic.Data
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage="Morate uneti ime kategorije")]
        public string Name { get; set; }
    }
}
