using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab_07.Models
{
    public class Category
    {
        [Key]
        public int MaLoai { get; set; }

        [Required(ErrorMessage = "Tên loại không được để trống")]
        [Display(Name = "Tên Loại")]
        public string? TenLoai { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
