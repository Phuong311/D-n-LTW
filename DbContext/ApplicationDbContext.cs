using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Models;

namespace QuanLyVatTu.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<DonViTinh> DonViTinhs { get; set; }
        public DbSet<NhomVatTu> NhomVatTus { get; set; }
        public DbSet<VatTu> VatTus { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public DbSet<PhieuXuat> PhieuXuats { get; set; }
        public DbSet<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình các ràng buộc và mối quan hệ
            modelBuilder.Entity<VatTu>()
                .HasIndex(v => v.MaVatTu)
                .IsUnique();

            modelBuilder.Entity<NhomVatTu>()
                .HasIndex(n => n.MaNhom)
                .IsUnique();

            modelBuilder.Entity<NhaCungCap>()
                .HasIndex(n => n.MaNCC)
                .IsUnique();

            modelBuilder.Entity<PhieuNhap>()
                .HasIndex(p => p.SoPhieu)
                .IsUnique();

            modelBuilder.Entity<PhieuXuat>()
                .HasIndex(p => p.SoPhieu)
                .IsUnique();

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(ct => ct.PhieuNhap)
                .WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(ct => ct.PhieuNhapId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietPhieuXuat>()
                .HasOne(ct => ct.PhieuXuat)
                .WithMany(p => p.ChiTietPhieuXuats)
                .HasForeignKey(ct => ct.PhieuXuatId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class VatTuService
    {
        private readonly ApplicationDbContext _context;

        public VatTuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CapNhatGiaVon(int vatTuId)
        {
            var vatTu = await _context.VatTus.FindAsync(vatTuId);
            if (vatTu == null) return;

            // Lấy tất cả chi tiết nhập của vật tư
            var chiTietNhaps = await _context.ChiTietPhieuNhaps
                .Where(ct => ct.VatTuId == vatTuId)
                .OrderBy(ct => ct.PhieuNhap.NgayNhap)
                .ToListAsync();

            decimal tongSoLuong = 0;
            decimal tongGiaTri = 0;

            foreach (var ct in chiTietNhaps)
            {
                tongSoLuong += ct.SoLuong;
                tongGiaTri += ct.ThanhTien;
            }

            // Tính giá vốn bình quân
            if (tongSoLuong > 0)
            {
                vatTu.GiaVon = tongGiaTri / tongSoLuong;
            }

            await _context.SaveChangesAsync();
        }
    }
}