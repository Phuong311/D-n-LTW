using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVatTu.Models
{
    public class DonViTinh
    {
        [Key]
        public int Id { get; set; }

        

        [Required(ErrorMessage = "Tên đơn vị tính là bắt buộc")]
        [Display(Name = "Tên đơn vị")]
        public string TenDonVi { get; set; } = string.Empty;

        [Display(Name = "Mô tả")]
        [MaxLength(500)]
        public string? MoTa { get; set; }

        public virtual ICollection<VatTu>? VatTus { get; set; }
    }
}