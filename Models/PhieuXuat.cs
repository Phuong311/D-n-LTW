using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVatTu.Models
{
    public class PhieuXuat
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Số phiếu là bắt buộc")]
        [Display(Name = "Số phiếu")]
        [MaxLength(20)]
        public string SoPhieu { get; set; } = string.Empty;

        [Display(Name = "Ngày xuất")]
        public DateTime NgayXuat { get; set; } = DateTime.Now;

        [Display(Name = "Lý do xuất")]
        [MaxLength(500)]
        public string? LyDoXuat { get; set; }

        [Display(Name = "Tổng tiền")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [Display(Name = "Ghi chú")]
        [MaxLength(500)]
        public string? GhiChu { get; set; }

        public virtual ICollection<ChiTietPhieuXuat>? ChiTietPhieuXuats { get; set; }
    }
}