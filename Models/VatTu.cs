using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVatTu.Models
{
    public class VatTu
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã vật tư là bắt buộc")]
        [Display(Name = "Mã vật tư")]
        [MaxLength(20)]
        public string MaVatTu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên vật tư là bắt buộc")]
        [Display(Name = "Tên vật tư")]
        [MaxLength(200)]
        public string TenVatTu { get; set; } = string.Empty;

        [Display(Name = "Nhóm vật tư")]
        public int NhomVatTuId { get; set; }

        [Display(Name = "Đơn vị tính")]
        public int DonViTinhId { get; set; }

        [Display(Name = "Số lượng tồn")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuongTon { get; set; }

        [Display(Name = "Giá vốn")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaVon { get; set; }

        [Display(Name = "Mô tả")]
        [MaxLength(500)]
        public string? MoTa { get; set; }

        [ForeignKey("NhomVatTuId")]
        public virtual NhomVatTu? NhomVatTu { get; set; }

        [ForeignKey("DonViTinhId")]
        public virtual DonViTinh? DonViTinh { get; set; }

        public virtual ICollection<ChiTietPhieuNhap>? ChiTietPhieuNhaps { get; set; }
        public virtual ICollection<ChiTietPhieuXuat>? ChiTietPhieuXuats { get; set; }
    }
}