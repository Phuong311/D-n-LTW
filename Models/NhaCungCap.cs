using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVatTu.Models
{
    public class NhaCungCap
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã nhà cung cấp là bắt buộc")]
        [Display(Name = "Mã NCC")]
        [MaxLength(20)]
        public string MaNCC { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên nhà cung cấp là bắt buộc")]
        [Display(Name = "Tên NCC")]
        [MaxLength(200)]
        public string TenNCC { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        [MaxLength(500)]
        public string? DiaChi { get; set; }

        [Display(Name = "Điện thoại")]
        [MaxLength(20)]
        public string? DienThoai { get; set; }

        [Display(Name = "Email")]
        [MaxLength(100)]
        public string? Email { get; set; }

        public virtual ICollection<PhieuNhap>? PhieuNhaps { get; set; }
    }
}