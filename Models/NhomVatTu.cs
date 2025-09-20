using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVatTu.Models
{
    public class NhomVatTu
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã nhóm vật tư là bắt buộc")]
        [Display(Name = "Mã nhóm")]
        [MaxLength(20)]
        public string MaNhom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên nhóm vật tư là bắt buộc")]
        [Display(Name = "Tên nhóm")]
        [MaxLength(200)]
        public string TenNhom { get; set; } = string.Empty;

        [Display(Name = "Mô tả")]
        [MaxLength(500)]
        public string? MoTa { get; set; }

        public virtual ICollection<VatTu>? VatTus { get; set; }
    }
}