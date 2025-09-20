using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVatTu.Models
{
    public class PhieuNhap
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Số phiếu là bắt buộc")]
        [Display(Name = "Số phiếu")]
        [MaxLength(20)]
        public string SoPhieu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ngày nhập là bắt buộc")]
        [Display(Name = "Ngày nhập")]
        [DataType(DataType.Date)]
        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Display(Name = "Nhà cung cấp")]
        public int NhaCungCapId { get; set; }

        [Display(Name = "Tổng tiền")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [Display(Name = "Ghi chú")]
        [MaxLength(500)]
        public string? GhiChu { get; set; }

        [ForeignKey("NhaCungCapId")]
        public virtual NhaCungCap? NhaCungCap { get; set; }

        public virtual ICollection<ChiTietPhieuNhap>? ChiTietPhieuNhaps { get; set; }
    }
}