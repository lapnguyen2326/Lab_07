using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab_07.Models
{
    public class Product
    {
        [Key]
        public int MaSanPham { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [Display(Name = "Tên Sản Phẩm")]
        public string? TenSanPham { get; set; }

        [Required(ErrorMessage = "Giá sản phẩm không được để trống")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0")]
        [Display(Name = "Giá")]
        public decimal Gia { get; set; }

        [Required(ErrorMessage = "Phải chọn loại sản phẩm")]
        [Display(Name = "Loại Sản Phẩm")]
        public int MaLoai { get; set; }

        [Display(Name = "Hình Ảnh")]
        public string? HinhAnh { get; set; }

        [ForeignKey("MaLoai")]
        public Category? Category { get; set; }
    }
}
