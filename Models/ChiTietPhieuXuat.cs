using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVatTu.Models
{
    public class ChiTietPhieuXuat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PhieuXuatId { get; set; }

        [Required]
        public int VatTuId { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Đơn giá là bắt buộc")]
        [Display(Name = "Đơn giá")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Display(Name = "Thành tiền")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        // Liên kết
        [ForeignKey("PhieuXuatId")]
        public virtual PhieuXuat? PhieuXuat { get; set; }

        [ForeignKey("VatTuId")]
        public virtual VatTu? VatTu { get; set; }
    }
}